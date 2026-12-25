using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace JamesThew.CatalogService.Services;

/// <summary>Small RESP client for the JSON string operations used by the public catalog cache.</summary>
public sealed class RedisCatalogCache(IConfiguration configuration, ILogger<RedisCatalogCache> logger) : IDisposable
{
    private static int safePortCursor = 33000;
    private readonly bool enabled = configuration.GetValue("Redis:Enabled", true);
    private readonly string host = configuration["Redis:Host"] ?? "localhost";
    private readonly int port = configuration.GetValue("Redis:Port", 6379);
    private readonly string? password = configuration["Redis:Password"];
    private readonly SemaphoreSlim connectionLock = new(1, 1);
    private long skipUntilTickCount64;
    private TcpClient? client;
    private NetworkStream? stream;

    public async Task<string?> GetAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var response = await ExecuteAsync(["GET", key], cancellationToken);
            return response.Payload is null ? null : Encoding.UTF8.GetString(response.Payload);
        }
        catch (Exception exception) when (IsUnavailable(exception, cancellationToken))
        {
            logger.LogDebug(exception, "Redis catalog cache read failed for {CacheKey}.", key);
            return null;
        }
    }

    public async Task SetAsync(string key, string value, int ttlSeconds, CancellationToken cancellationToken)
    {
        try
        {
            await ExecuteAsync(["SET", key, value, "EX", ttlSeconds.ToString(CultureInfo.InvariantCulture)], cancellationToken);
        }
        catch (Exception exception) when (IsUnavailable(exception, cancellationToken))
        {
            logger.LogDebug(exception, "Redis catalog cache write failed for {CacheKey}.", key);
        }
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            await ExecuteAsync(["DEL", key], cancellationToken);
        }
        catch (Exception exception) when (IsUnavailable(exception, cancellationToken))
        {
            logger.LogDebug(exception, "Redis catalog cache cleanup failed for {CacheKey}.", key);
        }
    }

    public async Task InvalidateAsync(CancellationToken cancellationToken)
    {
        try
        {
            await ExecuteAsync(["INCR", "catalog:cache:version"], cancellationToken);
        }
        catch (Exception exception) when (IsUnavailable(exception, cancellationToken))
        {
            logger.LogWarning(exception, "Redis catalog cache invalidation failed; entries will expire by TTL.");
        }
    }

    public void Dispose()
    {
        ResetConnection();
        connectionLock.Dispose();
    }

    private void ResetConnection()
    {
        try { stream?.Dispose(); } catch { /* ignore cleanup error */ }
        try { client?.Dispose(); } catch { /* ignore cleanup error */ }
        stream = null;
        client = null;
    }

    private async Task<RedisReply> ExecuteAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        if (!enabled || Environment.TickCount64 < Interlocked.Read(ref skipUntilTickCount64))
        {
            throw new SocketException((int)SocketError.ConnectionRefused);
        }

        await connectionLock.WaitAsync(cancellationToken);
        try
        {
            await EnsureConnectedAsync(cancellationToken);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(1));
            await WriteCommandAsync(stream!, arguments, timeout.Token);
            return await ReadReplyAsync(stream!, timeout.Token);
        }
        catch
        {
            ResetConnection();
            throw;
        }
        finally
        {
            connectionLock.Release();
        }
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (stream is not null && client?.Connected == true)
        {
            return;
        }

        ResetConnection();
        using var connectTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        connectTimeout.CancelAfter(TimeSpan.FromMilliseconds(500));

        for (var attempt = 0; ; attempt++)
        {
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                if (attempt > 0 && (host is "127.0.0.1" or "localhost"))
                {
                    var localPort = 33000 + (Interlocked.Increment(ref safePortCursor) % 4000);
                    socket.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Loopback, localPort));
                }

                await socket.ConnectAsync(host, port, connectTimeout.Token);
                client = new TcpClient { Client = socket, NoDelay = true };
                stream = client.GetStream();

                if (!string.IsNullOrEmpty(password))
                {
                    await WriteCommandAsync(stream, ["AUTH", password], connectTimeout.Token);
                    var authReply = await ReadReplyAsync(stream, connectTimeout.Token);
                    if (authReply.Type != '+') throw new InvalidOperationException("Redis authentication failed.");
                }

                return;
            }
            catch (SocketException ex) when (
                (ex.SocketErrorCode == SocketError.AccessDenied || ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
                && attempt < 32)
            {
                socket.Dispose();
            }
            catch (Exception ex) when (IsUnavailable(ex, cancellationToken))
            {
                socket.Dispose();
                Interlocked.Exchange(ref skipUntilTickCount64, Environment.TickCount64 + 5000);
                throw;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }
    }

    private static async Task WriteCommandAsync(
        NetworkStream stream,
        IReadOnlyList<string> arguments,
        CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        WriteAscii(buffer, $"*{arguments.Count}\r\n");
        foreach (var argument in arguments)
        {
            var value = Encoding.UTF8.GetBytes(argument);
            WriteAscii(buffer, $"${value.Length}\r\n");
            buffer.Write(value);
            WriteAscii(buffer, "\r\n");
        }

        await stream.WriteAsync(buffer.ToArray(), cancellationToken);
    }

    private static async Task<RedisReply> ReadReplyAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var prefix = await ReadByteAsync(stream, cancellationToken);
        var line = await ReadLineAsync(stream, cancellationToken);
        if (prefix == '-') throw new InvalidOperationException($"Redis command failed: {line}");
        if (prefix == '$')
        {
            var length = int.Parse(line, CultureInfo.InvariantCulture);
            if (length < 0) return new RedisReply(prefix, null, null);
            var payload = new byte[length];
            await stream.ReadExactlyAsync(payload, cancellationToken);
            await ExpectCrLfAsync(stream, cancellationToken);
            return new RedisReply(prefix, payload, null);
        }

        if (prefix == ':')
        {
            return new RedisReply(prefix, null, long.Parse(line, CultureInfo.InvariantCulture));
        }

        return new RedisReply(prefix, Encoding.UTF8.GetBytes(line), null);
    }

    private static async Task<string> ReadLineAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        using var line = new MemoryStream();
        while (true)
        {
            var value = await ReadByteAsync(stream, cancellationToken);
            if (value == '\r')
            {
                if (await ReadByteAsync(stream, cancellationToken) != '\n')
                    throw new IOException("Redis returned an invalid line ending.");
                return Encoding.UTF8.GetString(line.ToArray());
            }

            line.WriteByte(value);
        }
    }

    private static async Task ExpectCrLfAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        if (await ReadByteAsync(stream, cancellationToken) != '\r' ||
            await ReadByteAsync(stream, cancellationToken) != '\n')
        {
            throw new IOException("Redis returned an invalid bulk string ending.");
        }
    }

    private static async Task<byte> ReadByteAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var value = new byte[1];
        if (await stream.ReadAsync(value.AsMemory(), cancellationToken) != 1)
            throw new IOException("Redis closed the connection before completing a response.");
        return value[0];
    }

    private static void WriteAscii(Stream stream, string value) =>
        stream.Write(Encoding.ASCII.GetBytes(value));

    private static bool IsUnavailable(Exception exception, CancellationToken cancellationToken) =>
        exception is IOException or SocketException or InvalidOperationException ||
        (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private sealed record RedisReply(byte Type, byte[]? Payload, long? Integer);
}
