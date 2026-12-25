"""Pure-Python Wire-Level AMQP 0-9-1 (:5672) & RESP2 Redis (:6379) QA Brokers.

Uses ONLY Python 3.12 standard library (`asyncio`, `struct`, `time`, `collections`) — zero
third-party packages or OS installs required.

Implements real wire-level protocols spoken by the compiled .NET 10 microservices:
1. AMQP 0-9-1 (`RabbitMQ.Client 7.2.2`):
   - Connection.Start / StartOk / Tune / TuneOk / Open / OpenOk / Close / CloseOk & Heartbeats
   - Channel.Open / OpenOk / Close / CloseOk
   - Confirm.Select / SelectOk + Basic.Ack publisher confirmations (Transactional Outbox)
   - Exchange.Declare / DeclareOk / Delete / DeleteOk (`direct`, `topic`, `fanout`)
   - Queue.Declare / DeclareOk (including `passive`, default-exchange binding, `x-dead-letter-exchange`,
     and `406 PRECONDITION_FAILED` on inequivalent DLX args) / Bind / BindOk / Purge / Delete
   - Basic.Qos / Consume / Cancel / Publish / Deliver / Ack / Nack / Reject (with requeue & DLX routing)
2. RESP2 Redis (`RedisCatalogCache` & `RedisVoteGuard`):
   - `PING`, `AUTH`, `GET`, `SET` (with `NX` & `EX`), `DEL`, `INCR`, `EVAL` (vote counter Lua sync), `FLUSHALL`
"""

from __future__ import annotations

import asyncio
from collections import deque
from dataclasses import dataclass, field
import signal
import struct
import sys
import time
from typing import Any

FRAME_METHOD = 1
FRAME_HEADER = 2
FRAME_BODY = 3
FRAME_HEARTBEAT = 8
FRAME_END = 0xCE


# ═════════════════════════════════════════════════════════════════════════════
# 1. AMQP 0-9-1 BINARY ENCODING & DECODING HELPERS
# ═════════════════════════════════════════════════════════════════════════════

def pack_shortstr(s: str) -> bytes:
    b = s.encode("utf-8")
    return struct.pack(">B", len(b)) + b


def pack_longstr(b: bytes | str) -> bytes:
    raw = b.encode("utf-8") if isinstance(b, str) else b
    return struct.pack(">I", len(raw)) + raw


def pack_table(table: dict[str, tuple[str, Any]]) -> bytes:
    buf = bytearray()
    for key, (tag, val) in table.items():
        buf.extend(pack_shortstr(key))
        buf.extend(tag.encode("ascii"))
        if tag == "S":
            buf.extend(pack_longstr(val))
        elif tag == "t":
            buf.extend(struct.pack(">B", 1 if val else 0))
        elif tag == "I":
            buf.extend(struct.pack(">i", int(val)))
        elif tag == "l":
            buf.extend(struct.pack(">q", int(val)))
        elif tag == "F":
            buf.extend(pack_table(val))
        elif tag == "V":
            pass
        else:
            raise ValueError(f"Unsupported pack_table tag: {tag}")
    return struct.pack(">I", len(buf)) + bytes(buf)


class AmqpReader:
    def __init__(self, data: bytes, offset: int = 0) -> None:
        self.data = data
        self.offset = offset

    def read_u8(self) -> int:
        (v,) = struct.unpack_from(">B", self.data, self.offset)
        self.offset += 1
        return v

    def read_u16(self) -> int:
        (v,) = struct.unpack_from(">H", self.data, self.offset)
        self.offset += 2
        return v

    def read_u32(self) -> int:
        (v,) = struct.unpack_from(">I", self.data, self.offset)
        self.offset += 4
        return v

    def read_u64(self) -> int:
        (v,) = struct.unpack_from(">Q", self.data, self.offset)
        self.offset += 8
        return v

    def read_shortstr(self) -> str:
        ln = self.read_u8()
        s = self.data[self.offset : self.offset + ln].decode("utf-8", errors="replace")
        self.offset += ln
        return s

    def read_longstr(self) -> bytes:
        ln = self.read_u32()
        b = self.data[self.offset : self.offset + ln]
        self.offset += ln
        return b

    def read_table(self) -> dict[str, Any]:
        table_len = self.read_u32()
        end = self.offset + table_len
        out: dict[str, Any] = {}
        while self.offset < end:
            key = self.read_shortstr()
            out[key] = self._read_field_value()
        self.offset = end
        return out

    def _read_field_value(self) -> Any:
        tag = chr(self.read_u8())
        if tag == "t":
            return bool(self.read_u8())
        if tag == "b":
            (v,) = struct.unpack_from(">b", self.data, self.offset)
            self.offset += 1
            return v
        if tag == "B":
            return self.read_u8()
        if tag == "s":
            (v,) = struct.unpack_from(">h", self.data, self.offset)
            self.offset += 2
            return v
        if tag == "u":
            return self.read_u16()
        if tag == "I":
            (v,) = struct.unpack_from(">i", self.data, self.offset)
            self.offset += 4
            return v
        if tag == "i":
            return self.read_u32()
        if tag == "l":
            (v,) = struct.unpack_from(">q", self.data, self.offset)
            self.offset += 8
            return v
        if tag in ("L", "T"):
            return self.read_u64()
        if tag == "f":
            (v,) = struct.unpack_from(">f", self.data, self.offset)
            self.offset += 4
            return v
        if tag == "d":
            (v,) = struct.unpack_from(">d", self.data, self.offset)
            self.offset += 8
            return v
        if tag == "S":
            return self.read_longstr().decode("utf-8", errors="replace")
        if tag == "x":
            return self.read_longstr()
        if tag == "F":
            return self.read_table()
        if tag == "A":
            arr_len = self.read_u32()
            arr_end = self.offset + arr_len
            items = []
            while self.offset < arr_end:
                items.append(self._read_field_value())
            self.offset = arr_end
            return items
        if tag == "V":
            return None
        if tag == "D":
            self.offset += 5
            return None
        raise ValueError(f"Unknown AMQP field tag: {tag!r}")


def build_frame(frame_type: int, channel: int, payload: bytes) -> bytes:
    return struct.pack(">BHI", frame_type, channel, len(payload)) + payload + bytes([FRAME_END])


def build_method_frame(channel: int, class_id: int, method_id: int, args: bytes = b"") -> bytes:
    return build_frame(FRAME_METHOD, channel, struct.pack(">HH", class_id, method_id) + args)


def topic_matches(pattern: str, routing_key: str) -> bool:
    if pattern == "#":
        return True
    p_parts = pattern.split(".") if pattern else []
    r_parts = routing_key.split(".") if routing_key else []

    def _match(pi: int, ri: int) -> bool:
        if pi == len(p_parts) and ri == len(r_parts):
            return True
        if pi == len(p_parts):
            return False
        token = p_parts[pi]
        if token == "#":
            if pi + 1 == len(p_parts):
                return True
            return any(_match(pi + 1, k) for k in range(ri, len(r_parts) + 1))
        if ri < len(r_parts) and (token == "*" or token == r_parts[ri]):
            return _match(pi + 1, ri + 1)
        return False

    return _match(0, 0)


# ═════════════════════════════════════════════════════════════════════════════
# 2. AMQP 0-9-1 BROKER STATE & CLIENT CONNECTION HANDLER
# ═════════════════════════════════════════════════════════════════════════════

@dataclass
class AmqpMessage:
    exchange: str
    routing_key: str
    raw_properties: bytes
    body: bytes
    redelivered: bool = False


@dataclass
class ConsumerRegistration:
    channel_state: "ChannelState"
    consumer_tag: str
    no_ack: bool


@dataclass
class AmqpQueue:
    name: str
    durable: bool
    exclusive: bool
    auto_delete: bool
    arguments: dict[str, Any] = field(default_factory=dict)
    messages: deque[AmqpMessage] = field(default_factory=deque)
    consumers: list[ConsumerRegistration] = field(default_factory=list)
    rr_index: int = 0


@dataclass
class AmqpExchange:
    name: str
    ex_type: str  # 'direct' | 'topic' | 'fanout'
    bindings: list[tuple[str, str]] = field(default_factory=list)  # (queue_name, routing_key)


class AmqpBrokerState:
    def __init__(self) -> None:
        self.exchanges: dict[str, AmqpExchange] = {
            "": AmqpExchange("", "direct"),
            "amq.direct": AmqpExchange("amq.direct", "direct"),
            "amq.topic": AmqpExchange("amq.topic", "topic"),
            "amq.fanout": AmqpExchange("amq.fanout", "fanout"),
        }
        self.queues: dict[str, AmqpQueue] = {}
        self._auto_q_seq = 0

    def next_generated_queue_name(self) -> str:
        self._auto_q_seq += 1
        return f"amq.gen-selqa-{self._auto_q_seq}"

    def route_message(self, exchange_name: str, routing_key: str, raw_props: bytes, body: bytes) -> set[str]:
        touched_queues: set[str] = set()
        if exchange_name == "":
            if routing_key in self.queues:
                self.queues[routing_key].messages.append(AmqpMessage("", routing_key, raw_props, body))
                touched_queues.add(routing_key)
            return touched_queues

        ex = self.exchanges.get(exchange_name)
        if ex is None:
            return touched_queues

        matched_q_names: list[str] = []
        for q_name, bind_key in ex.bindings:
            if q_name not in self.queues or q_name in matched_q_names:
                continue
            if ex.ex_type == "fanout":
                matched_q_names.append(q_name)
            elif ex.ex_type == "direct" and bind_key == routing_key:
                matched_q_names.append(q_name)
            elif ex.ex_type == "topic" and topic_matches(bind_key, routing_key):
                matched_q_names.append(q_name)

        for q_name in matched_q_names:
            self.queues[q_name].messages.append(AmqpMessage(exchange_name, routing_key, raw_props, body))
            touched_queues.add(q_name)
        return touched_queues

    async def pump_queue(self, q_name: str) -> None:
        q = self.queues.get(q_name)
        if q is None or not q.messages or not q.consumers:
            return

        while q.messages and q.consumers:
            delivered_any = False
            n = len(q.consumers)
            for step in range(n):
                idx = (q.rr_index + step) % n
                reg = q.consumers[idx]
                ch = reg.channel_state
                if not ch.is_open or ch.conn.closed:
                    continue
                if not reg.no_ack and ch.prefetch_count > 0 and len(ch.unacked) >= ch.prefetch_count:
                    continue

                msg = q.messages.popleft()
                q.rr_index = (idx + 1) % n
                ch.delivery_seq += 1
                dtag = ch.delivery_seq
                if not reg.no_ack:
                    ch.unacked[dtag] = (q_name, msg)

                await ch.conn.send_delivery(ch.channel_id, reg.consumer_tag, dtag, msg)
                delivered_any = True
                break

            if not delivered_any:
                break


@dataclass
class PendingPublish:
    exchange: str
    routing_key: str
    mandatory: bool
    expected_size: int = 0
    raw_properties: bytes = b"\x00\x00"
    body_chunks: bytearray = field(default_factory=bytearray)


@dataclass
class ChannelState:
    conn: "AmqpClientSession"
    channel_id: int
    is_open: bool = True
    confirm_mode: bool = False
    publish_seq: int = 0
    delivery_seq: int = 0
    prefetch_count: int = 0
    unacked: dict[int, tuple[str, AmqpMessage]] = field(default_factory=dict)
    pending_publish: PendingPublish | None = None
    consumer_seq: int = 0


class AmqpClientSession:
    def __init__(self, broker: AmqpBrokerState, reader: asyncio.StreamReader, writer: asyncio.StreamWriter) -> None:
        self.broker = broker
        self.reader = reader
        self.writer = writer
        self.write_lock = asyncio.Lock()
        self.channels: dict[int, ChannelState] = {}
        self.closed = False
        self.heartbeat_sec = 60
        self._hb_task: asyncio.Task[None] | None = None

    async def send_raw(self, data: bytes) -> None:
        if self.closed:
            return
        async with self.write_lock:
            try:
                self.writer.write(data)
                await self.writer.drain()
            except Exception:
                self.closed = True

    async def send_method(self, channel: int, class_id: int, method_id: int, args: bytes = b"") -> None:
        await self.send_raw(build_method_frame(channel, class_id, method_id, args))

    async def send_delivery(self, channel: int, consumer_tag: str, delivery_tag: int, msg: AmqpMessage) -> None:
        deliver_args = (
            pack_shortstr(consumer_tag)
            + struct.pack(">QB", delivery_tag, 1 if msg.redelivered else 0)
            + pack_shortstr(msg.exchange)
            + pack_shortstr(msg.routing_key)
        )
        header_payload = struct.pack(">HHQ", 60, 0, len(msg.body)) + msg.raw_properties
        frames = bytearray()
        frames.extend(build_method_frame(channel, 60, 60, deliver_args))
        frames.extend(build_frame(FRAME_HEADER, channel, header_payload))
        if msg.body:
            # Chunk into <= 65536-byte body frames
            for off in range(0, len(msg.body), 65536):
                frames.extend(build_frame(FRAME_BODY, channel, msg.body[off : off + 65536]))
        await self.send_raw(bytes(frames))

    async def _heartbeat_loop(self) -> None:
        interval = max(10.0, self.heartbeat_sec / 2.0)
        while not self.closed:
            await asyncio.sleep(interval)
            if self.closed:
                break
            await self.send_raw(build_frame(FRAME_HEARTBEAT, 0, b""))

    async def cleanup(self) -> None:
        self.closed = True
        if self._hb_task is not None:
            self._hb_task.cancel()
        touched: set[str] = set()
        for ch in list(self.channels.values()):
            touched.update(self._cleanup_channel_sync(ch))
        self.channels.clear()
        for q_name in touched:
            await self.broker.pump_queue(q_name)
        try:
            self.writer.close()
        except Exception:
            pass

    def _cleanup_channel_sync(self, ch: ChannelState) -> set[str]:
        ch.is_open = False
        touched: set[str] = set()
        for q in self.broker.queues.values():
            q.consumers = [c for c in q.consumers if c.channel_state is not ch]
        for q_name, msg in reversed(list(ch.unacked.values())):
            if q_name in self.broker.queues:
                msg.redelivered = True
                self.broker.queues[q_name].messages.appendleft(msg)
                touched.add(q_name)
        ch.unacked.clear()
        return touched

    async def run(self) -> None:
        try:
            proto = await self.reader.readexactly(8)
            if proto != b"AMQP\x00\x00\x09\x01":
                await self.send_raw(b"AMQP\x00\x00\x09\x01")
                return

            caps = {
                "publisher_confirms": ("t", True),
                "basic.nack": ("t", True),
                "consumer_cancel_notify": ("t", True),
                "exchange_exchange_bindings": ("t", True),
                "connection.blocked": ("t", True),
            }
            props = {
                "product": ("S", "JamesThewQaAmqpBroker"),
                "version": ("S", "3.13.0"),
                "platform": ("S", "Python 3.12 stdlib"),
                "capabilities": ("F", caps),
            }
            start_args = (
                struct.pack(">BB", 0, 9)
                + pack_table(props)
                + pack_longstr(b"PLAIN AMQPLAIN")
                + pack_longstr(b"en_US")
            )
            await self.send_method(0, 10, 10, start_args)

            while not self.closed:
                hdr = await self.reader.readexactly(7)
                f_type, channel_id, size = struct.unpack(">BHI", hdr)
                payload = await self.reader.readexactly(size)
                end_byte = await self.reader.readexactly(1)
                if end_byte[0] != FRAME_END:
                    break

                if f_type == FRAME_HEARTBEAT:
                    continue
                if f_type == FRAME_METHOD:
                    await self._handle_method(channel_id, payload)
                elif f_type == FRAME_HEADER:
                    await self._handle_header(channel_id, payload)
                elif f_type == FRAME_BODY:
                    await self._handle_body(channel_id, payload)
        except (asyncio.IncompleteReadError, ConnectionError, OSError):
            pass
        finally:
            await self.cleanup()

    async def _close_channel_with_error(
        self,
        channel_id: int,
        reply_code: int,
        reply_text: str,
        class_id: int,
        method_id: int,
    ) -> None:
        ch = self.channels.get(channel_id)
        if ch is not None:
            touched = self._cleanup_channel_sync(ch)
            for q_name in touched:
                await self.broker.pump_queue(q_name)
        args = struct.pack(">H", reply_code) + pack_shortstr(reply_text) + struct.pack(">HH", class_id, method_id)
        await self.send_method(channel_id, 20, 40, args)

    async def _handle_method(self, channel_id: int, payload: bytes) -> None:
        r = AmqpReader(payload)
        class_id = r.read_u16()
        method_id = r.read_u16()

        # ── Connection (10) ──
        if class_id == 10:
            if method_id == 11:  # StartOk
                tune_args = struct.pack(">HIH", 2047, 131072, 60)
                await self.send_method(0, 10, 30, tune_args)
            elif method_id == 31:  # TuneOk
                _ch_max = r.read_u16()
                _fr_max = r.read_u32()
                hb = r.read_u16()
                self.heartbeat_sec = hb
                if hb > 0 and self._hb_task is None:
                    self._hb_task = asyncio.create_task(self._heartbeat_loop())
            elif method_id == 40:  # Open
                await self.send_method(0, 10, 41, pack_shortstr(""))
            elif method_id == 50:  # Close
                await self.send_method(0, 10, 51)
                self.closed = True
            elif method_id == 51:  # CloseOk
                self.closed = True
            return

        # ── Channel (20) ──
        if class_id == 20:
            if method_id == 10:  # Channel.Open
                self.channels[channel_id] = ChannelState(self, channel_id)
                await self.send_method(channel_id, 20, 11, pack_longstr(b""))
            elif method_id == 40:  # Channel.Close
                ch = self.channels.pop(channel_id, None)
                if ch is not None:
                    touched = self._cleanup_channel_sync(ch)
                    for q_name in touched:
                        await self.broker.pump_queue(q_name)
                await self.send_method(channel_id, 20, 41)
            elif method_id == 41:  # Channel.CloseOk
                self.channels.pop(channel_id, None)
            return

        ch = self.channels.get(channel_id)
        if ch is None:
            ch = ChannelState(self, channel_id)
            self.channels[channel_id] = ch

        # ── Confirm (85) ──
        if class_id == 85 and method_id == 10:  # Confirm.Select
            nowait = bool(r.read_u8() & 1)
            ch.confirm_mode = True
            ch.publish_seq = 0
            if not nowait:
                await self.send_method(channel_id, 85, 11)
            return

        # ── Exchange (40) ──
        if class_id == 40:
            if method_id == 10:  # Exchange.Declare
                _ticket = r.read_u16()
                ex_name = r.read_shortstr()
                ex_type = r.read_shortstr() or "direct"
                bits = r.read_u8()
                passive = bool(bits & 1)
                nowait = bool(bits & 16)
                _args = r.read_table()
                if passive and ex_name not in self.broker.exchanges:
                    await self._close_channel_with_error(channel_id, 404, f"NOT_FOUND - no exchange '{ex_name}'", 40, 10)
                    return
                if ex_name not in self.broker.exchanges:
                    self.broker.exchanges[ex_name] = AmqpExchange(ex_name, ex_type.lower())
                if not nowait:
                    await self.send_method(channel_id, 40, 11)
            elif method_id == 20:  # Exchange.Delete
                _ticket = r.read_u16()
                ex_name = r.read_shortstr()
                bits = r.read_u8()
                nowait = bool(bits & 2)
                if ex_name not in ("", "amq.direct", "amq.topic", "amq.fanout"):
                    self.broker.exchanges.pop(ex_name, None)
                if not nowait:
                    await self.send_method(channel_id, 40, 21)
            return

        # ── Queue (50) ──
        if class_id == 50:
            if method_id == 10:  # Queue.Declare
                _ticket = r.read_u16()
                q_name = r.read_shortstr() or self.broker.next_generated_queue_name()
                bits = r.read_u8()
                passive = bool(bits & 1)
                durable = bool(bits & 2)
                exclusive = bool(bits & 4)
                auto_delete = bool(bits & 8)
                nowait = bool(bits & 16)
                args = r.read_table()

                existing = self.broker.queues.get(q_name)
                if passive:
                    if existing is None:
                        await self._close_channel_with_error(channel_id, 404, f"NOT_FOUND - no queue '{q_name}'", 50, 10)
                        return
                else:
                    if existing is not None:
                        old_dlx = existing.arguments.get("x-dead-letter-exchange")
                        new_dlx = args.get("x-dead-letter-exchange")
                        if old_dlx != new_dlx:
                            await self._close_channel_with_error(
                                channel_id,
                                406,
                                f"PRECONDITION_FAILED - inequivalent arg 'x-dead-letter-exchange' for queue '{q_name}'",
                                50,
                                10,
                            )
                            return
                    else:
                        existing = AmqpQueue(q_name, durable, exclusive, auto_delete, args)
                        self.broker.queues[q_name] = existing

                if not nowait and existing is not None:
                    ok_args = pack_shortstr(q_name) + struct.pack(">II", len(existing.messages), len(existing.consumers))
                    await self.send_method(channel_id, 50, 11, ok_args)
            elif method_id == 20:  # Queue.Bind
                _ticket = r.read_u16()
                q_name = r.read_shortstr()
                ex_name = r.read_shortstr()
                routing_key = r.read_shortstr()
                nowait = bool(r.read_u8() & 1)
                _args = r.read_table()
                ex = self.broker.exchanges.get(ex_name)
                if ex is None:
                    await self._close_channel_with_error(channel_id, 404, f"NOT_FOUND - no exchange '{ex_name}'", 50, 20)
                    return
                pair = (q_name, routing_key)
                if pair not in ex.bindings:
                    ex.bindings.append(pair)
                if not nowait:
                    await self.send_method(channel_id, 50, 21)
            elif method_id == 30:  # Queue.Purge
                _ticket = r.read_u16()
                q_name = r.read_shortstr()
                nowait = bool(r.read_u8() & 1)
                q = self.broker.queues.get(q_name)
                cnt = len(q.messages) if q else 0
                if q:
                    q.messages.clear()
                if not nowait:
                    await self.send_method(channel_id, 50, 31, struct.pack(">I", cnt))
            elif method_id == 40:  # Queue.Delete
                _ticket = r.read_u16()
                q_name = r.read_shortstr()
                bits = r.read_u8()
                if_unused = bool(bits & 1)
                if_empty = bool(bits & 2)
                nowait = bool(bits & 4)
                q = self.broker.queues.get(q_name)
                if q is not None:
                    if (if_unused and q.consumers) or (if_empty and q.messages):
                        await self._close_channel_with_error(
                            channel_id,
                            406,
                            f"PRECONDITION_FAILED - queue '{q_name}' in use or not empty",
                            50,
                            40,
                        )
                        return
                    cnt = len(q.messages)
                    self.broker.queues.pop(q_name, None)
                else:
                    cnt = 0
                if not nowait:
                    await self.send_method(channel_id, 50, 41, struct.pack(">I", cnt))
            return

        # ── Basic (60) ──
        if class_id == 60:
            if method_id == 10:  # Basic.Qos
                _p_size = r.read_u32()
                p_count = r.read_u16()
                _global = r.read_u8()
                ch.prefetch_count = p_count
                await self.send_method(channel_id, 60, 11)
            elif method_id == 20:  # Basic.Consume
                _ticket = r.read_u16()
                q_name = r.read_shortstr()
                c_tag = r.read_shortstr()
                bits = r.read_u8()
                no_ack = bool(bits & 2)
                nowait = bool(bits & 8)
                _args = r.read_table()
                q = self.broker.queues.get(q_name)
                if q is None:
                    await self._close_channel_with_error(channel_id, 404, f"NOT_FOUND - no queue '{q_name}'", 60, 20)
                    return
                if not c_tag:
                    ch.consumer_seq += 1
                    c_tag = f"amq.ctag-selqa-{channel_id}-{ch.consumer_seq}"
                q.consumers.append(ConsumerRegistration(ch, c_tag, no_ack))
                if not nowait:
                    await self.send_method(channel_id, 60, 21, pack_shortstr(c_tag))
                await self.broker.pump_queue(q_name)
            elif method_id == 30:  # Basic.Cancel
                c_tag = r.read_shortstr()
                nowait = bool(r.read_u8() & 1)
                for q in self.broker.queues.values():
                    q.consumers = [c for c in q.consumers if c.consumer_tag != c_tag]
                if not nowait:
                    await self.send_method(channel_id, 60, 31, pack_shortstr(c_tag))
            elif method_id == 40:  # Basic.Publish
                _ticket = r.read_u16()
                ex_name = r.read_shortstr()
                routing_key = r.read_shortstr()
                bits = r.read_u8()
                ch.pending_publish = PendingPublish(ex_name, routing_key, bool(bits & 1))
            elif method_id == 80:  # Basic.Ack
                dtag = r.read_u64()
                multiple = bool(r.read_u8() & 1)
                await self._ack_deliveries(ch, dtag, multiple)
            elif method_id == 90:  # Basic.Reject
                dtag = r.read_u64()
                requeue = bool(r.read_u8() & 1)
                await self._nack_deliveries(ch, dtag, multiple=False, requeue=requeue)
            elif method_id == 120:  # Basic.Nack
                dtag = r.read_u64()
                bits = r.read_u8()
                await self._nack_deliveries(ch, dtag, multiple=bool(bits & 1), requeue=bool(bits & 2))

    async def _handle_header(self, channel_id: int, payload: bytes) -> None:
        ch = self.channels.get(channel_id)
        if ch is None or ch.pending_publish is None:
            return
        _cls, _weight, body_size = struct.unpack_from(">HHQ", payload, 0)
        ch.pending_publish.expected_size = body_size
        ch.pending_publish.raw_properties = payload[12:] or b"\x00\x00"
        if body_size == 0:
            await self._finalize_publish(ch)

    async def _handle_body(self, channel_id: int, payload: bytes) -> None:
        ch = self.channels.get(channel_id)
        if ch is None or ch.pending_publish is None:
            return
        ch.pending_publish.body_chunks.extend(payload)
        if len(ch.pending_publish.body_chunks) >= ch.pending_publish.expected_size:
            await self._finalize_publish(ch)

    async def _finalize_publish(self, ch: ChannelState) -> None:
        pub = ch.pending_publish
        ch.pending_publish = None
        if pub is None:
            return
        body = bytes(pub.body_chunks[: pub.expected_size])
        touched = self.broker.route_message(pub.exchange, pub.routing_key, pub.raw_properties, body)

        if ch.confirm_mode:
            ch.publish_seq += 1
            await self.send_method(ch.channel_id, 60, 80, struct.pack(">QB", ch.publish_seq, 0))

        for q_name in touched:
            await self.broker.pump_queue(q_name)

    async def _ack_deliveries(self, ch: ChannelState, dtag: int, multiple: bool) -> None:
        touched: set[str] = set()
        tags = [t for t in ch.unacked if (t <= dtag if multiple else t == dtag)]
        if dtag == 0 and multiple:
            tags = list(ch.unacked.keys())
        for t in tags:
            q_name, _ = ch.unacked.pop(t)
            touched.add(q_name)
        for q_name in touched:
            await self.broker.pump_queue(q_name)

    async def _nack_deliveries(self, ch: ChannelState, dtag: int, multiple: bool, requeue: bool) -> None:
        touched: set[str] = set()
        tags = sorted(t for t in ch.unacked if (t <= dtag if multiple else t == dtag))
        if dtag == 0 and multiple:
            tags = sorted(ch.unacked.keys())
        for t in tags:
            q_name, msg = ch.unacked.pop(t)
            q = self.broker.queues.get(q_name)
            if requeue and q is not None:
                msg.redelivered = True
                q.messages.appendleft(msg)
                touched.add(q_name)
            elif q is not None:
                dlx = q.arguments.get("x-dead-letter-exchange")
                if isinstance(dlx, str) and dlx:
                    dlx_rk = q.arguments.get("x-dead-letter-routing-key") or msg.routing_key
                    touched.update(self.broker.route_message(dlx, str(dlx_rk), msg.raw_properties, msg.body))
        for q_name in touched:
            await self.broker.pump_queue(q_name)


# ═════════════════════════════════════════════════════════════════════════════
# 3. RESP2 REDIS QA SERVER (:6379)
# ═════════════════════════════════════════════════════════════════════════════

class RespRedisServerState:
    def __init__(self) -> None:
        self.store: dict[str, tuple[bytes, float | None]] = {}

    def _get_valid(self, key: str) -> bytes | None:
        entry = self.store.get(key)
        if entry is None:
            return None
        val, exp = entry
        if exp is not None and time.monotonic() >= exp:
            self.store.pop(key, None)
            return None
        return val

    def execute(self, args: list[bytes]) -> bytes:
        if not args:
            return b"-ERR empty command\r\n"
        cmd = args[0].decode("ascii", errors="replace").upper()

        if cmd == "PING":
            return b"+PONG\r\n"
        if cmd in ("AUTH", "SELECT", "QUIT"):
            return b"+OK\r\n"
        if cmd in ("FLUSHALL", "FLUSHDB"):
            self.store.clear()
            return b"+OK\r\n"
        if cmd == "GET" and len(args) >= 2:
            key = args[1].decode("utf-8", errors="replace")
            val = self._get_valid(key)
            if val is None:
                return b"$-1\r\n"
            return f"${len(val)}\r\n".encode("ascii") + val + b"\r\n"
        if cmd == "SET" and len(args) >= 3:
            key = args[1].decode("utf-8", errors="replace")
            val = args[2]
            nx = False
            exp_at: float | None = None
            idx = 3
            while idx < len(args):
                opt = args[idx].decode("ascii", errors="replace").upper()
                if opt == "NX":
                    nx = True
                    idx += 1
                elif opt == "EX" and idx + 1 < len(args):
                    ttl = int(args[idx + 1].decode("ascii"))
                    exp_at = time.monotonic() + max(1, ttl)
                    idx += 2
                elif opt == "PX" and idx + 1 < len(args):
                    pttl = int(args[idx + 1].decode("ascii"))
                    exp_at = time.monotonic() + max(0.001, pttl / 1000.0)
                    idx += 2
                else:
                    idx += 1
            if nx and self._get_valid(key) is not None:
                return b"$-1\r\n"
            self.store[key] = (val, exp_at)
            return b"+OK\r\n"
        if cmd == "DEL" and len(args) >= 2:
            removed = 0
            for raw_k in args[1:]:
                k = raw_k.decode("utf-8", errors="replace")
                if self._get_valid(k) is not None:
                    self.store.pop(k, None)
                    removed += 1
            return f":{removed}\r\n".encode("ascii")
        if cmd == "INCR" and len(args) >= 2:
            key = args[1].decode("utf-8", errors="replace")
            cur_raw = self._get_valid(key)
            cur_int = int(cur_raw.decode("ascii")) if cur_raw is not None else 0
            nxt = cur_int + 1
            self.store[key] = (str(nxt).encode("ascii"), None)
            return f":{nxt}\r\n".encode("ascii")
        if cmd == "EVAL" and len(args) >= 5:
            # Supports RedisVoteGuard.SynchronizeVoteCountAsync: EVAL <script> 1 <key> <sqlVoteCount>
            key = args[3].decode("utf-8", errors="replace")
            actual = int(args[4].decode("ascii"))
            cur_raw = self._get_valid(key)
            cur_val = int(cur_raw.decode("ascii")) if cur_raw is not None else None
            chosen = actual if (cur_val is None or cur_val < actual) else cur_val
            self.store[key] = (str(chosen).encode("ascii"), time.monotonic() + 31536000)
            return f":{chosen}\r\n".encode("ascii")

        return b"+OK\r\n"


async def handle_resp_client(
    state: RespRedisServerState,
    reader: asyncio.StreamReader,
    writer: asyncio.StreamWriter,
) -> None:
    try:
        while True:
            line = await reader.readline()
            if not line:
                break
            if line.startswith(b"*"):
                count = int(line[1:].strip())
                args: list[bytes] = []
                for _ in range(count):
                    bulk_hdr = await reader.readline()
                    if not bulk_hdr.startswith(b"$"):
                        raise ValueError("Invalid RESP bulk string header")
                    blen = int(bulk_hdr[1:].strip())
                    data = await reader.readexactly(blen)
                    await reader.readexactly(2)  # \r\n
                    args.append(data)
                reply = state.execute(args)
            else:
                parts = line.strip().split()
                reply = state.execute(parts)
            writer.write(reply)
            await writer.drain()
    except (asyncio.IncompleteReadError, ConnectionError, OSError, ValueError):
        pass
    finally:
        try:
            writer.close()
        except Exception:
            pass


# ═════════════════════════════════════════════════════════════════════════════
# 4. DAEMON ENTRYPOINT (SPAWNED BY stack_harness.py WHEN :5672 / :6379 OFFLINE)
# ═════════════════════════════════════════════════════════════════════════════

async def main_async(start_amqp: bool, start_redis: bool, amqp_port: int = 5672, redis_port: int = 6379) -> None:
    servers: list[asyncio.Server] = []
    amqp_state = AmqpBrokerState()
    redis_state = RespRedisServerState()

    if start_amqp:
        amqp_srv = await asyncio.start_server(
            lambda r, w: AmqpClientSession(amqp_state, r, w).run(),
            host="127.0.0.1",
            port=amqp_port,
        )
        servers.append(amqp_srv)
        print(f"QA AMQP 0-9-1 Broker listening on 127.0.0.1:{amqp_port}", flush=True)

    if start_redis:
        redis_srv = await asyncio.start_server(
            lambda r, w: handle_resp_client(redis_state, r, w),
            host="127.0.0.1",
            port=redis_port,
        )
        servers.append(redis_srv)
        print(f"QA RESP2 Redis Server listening on 127.0.0.1:{redis_port}", flush=True)

    stop_event = asyncio.Event()
    loop = asyncio.get_running_loop()
    for sig in (signal.SIGINT, signal.SIGTERM):
        try:
            loop.add_signal_handler(sig, stop_event.set)
        except NotImplementedError:
            pass

    await stop_event.wait()
    for srv in servers:
        srv.close()
        await srv.wait_closed()


if __name__ == "__main__":
    def _arg_int(flag: str, default: int) -> int:
        if flag in sys.argv:
            idx = sys.argv.index(flag)
            if idx + 1 < len(sys.argv):
                return int(sys.argv[idx + 1])
        return default

    has_mode_flag = "--amqp" in sys.argv or "--redis" in sys.argv
    want_amqp = "--amqp" in sys.argv or not has_mode_flag
    want_redis = "--redis" in sys.argv or not has_mode_flag
    a_port = _arg_int("--amqp-port", 5672)
    r_port = _arg_int("--redis-port", 6379)
    try:
        asyncio.run(main_async(want_amqp, want_redis, a_port, r_port))
    except KeyboardInterrupt:
        pass
