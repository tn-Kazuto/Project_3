# CON-EVENT — Contest import/outbox/event

- **Service / Thư mục:** `05-contest` — Contest - Announcement
- **Mã nguồn đối chiếu:** `services/contest/`
- **Tổng số test case:** **150** (`Critical`: 0 · `Major`: 150 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CON-EVENT-0001` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0001] | Major | Untested |
| 2 | `CON-EVENT-0002` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0002] | Major | Untested |
| 3 | `CON-EVENT-0003` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0003] | Major | Untested |
| 4 | `CON-EVENT-0004` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0004] | Major | Untested |
| 5 | `CON-EVENT-0005` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0005] | Major | Untested |
| 6 | `CON-EVENT-0006` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0006] | Major | Untested |
| 7 | `CON-EVENT-0007` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0007] | Major | Untested |
| 8 | `CON-EVENT-0008` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0008] | Major | Untested |
| 9 | `CON-EVENT-0009` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0009] | Major | Untested |
| 10 | `CON-EVENT-0010` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0010] | Major | Untested |
| 11 | `CON-EVENT-0011` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0011] | Major | Untested |
| 12 | `CON-EVENT-0012` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0012] | Major | Untested |
| 13 | `CON-EVENT-0013` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0013] | Major | Untested |
| 14 | `CON-EVENT-0014` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0014] | Major | Untested |
| 15 | `CON-EVENT-0015` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0015] | Major | Untested |
| 16 | `CON-EVENT-0016` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0016] | Major | Untested |
| 17 | `CON-EVENT-0017` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0017] | Major | Untested |
| 18 | `CON-EVENT-0018` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0018] | Major | Untested |
| 19 | `CON-EVENT-0019` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0019] | Major | Untested |
| 20 | `CON-EVENT-0020` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0020] | Major | Untested |
| 21 | `CON-EVENT-0021` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0021] | Major | Untested |
| 22 | `CON-EVENT-0022` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0022] | Major | Untested |
| 23 | `CON-EVENT-0023` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0023] | Major | Untested |
| 24 | `CON-EVENT-0024` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0024] | Major | Untested |
| 25 | `CON-EVENT-0025` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0025] | Major | Untested |
| 26 | `CON-EVENT-0026` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0026] | Major | Untested |
| 27 | `CON-EVENT-0027` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / SQL unavailable [CON-EVENT-0027] | Major | Untested |
| 28 | `CON-EVENT-0028` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0028] | Major | Untested |
| 29 | `CON-EVENT-0029` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0029] | Major | Untested |
| 30 | `CON-EVENT-0030` | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0030] | Major | Untested |
| 31 | `CON-EVENT-0031` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0031] | Major | Untested |
| 32 | `CON-EVENT-0032` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0032] | Major | Untested |
| 33 | `CON-EVENT-0033` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0033] | Major | Untested |
| 34 | `CON-EVENT-0034` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0034] | Major | Untested |
| 35 | `CON-EVENT-0035` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0035] | Major | Untested |
| 36 | `CON-EVENT-0036` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0036] | Major | Untested |
| 37 | `CON-EVENT-0037` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0037] | Major | Untested |
| 38 | `CON-EVENT-0038` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0038] | Major | Untested |
| 39 | `CON-EVENT-0039` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0039] | Major | Untested |
| 40 | `CON-EVENT-0040` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0040] | Major | Untested |
| 41 | `CON-EVENT-0041` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0041] | Major | Untested |
| 42 | `CON-EVENT-0042` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0042] | Major | Untested |
| 43 | `CON-EVENT-0043` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0043] | Major | Untested |
| 44 | `CON-EVENT-0044` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0044] | Major | Untested |
| 45 | `CON-EVENT-0045` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0045] | Major | Untested |
| 46 | `CON-EVENT-0046` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0046] | Major | Untested |
| 47 | `CON-EVENT-0047` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0047] | Major | Untested |
| 48 | `CON-EVENT-0048` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0048] | Major | Untested |
| 49 | `CON-EVENT-0049` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0049] | Major | Untested |
| 50 | `CON-EVENT-0050` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0050] | Major | Untested |
| 51 | `CON-EVENT-0051` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0051] | Major | Untested |
| 52 | `CON-EVENT-0052` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0052] | Major | Untested |
| 53 | `CON-EVENT-0053` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0053] | Major | Untested |
| 54 | `CON-EVENT-0054` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0054] | Major | Untested |
| 55 | `CON-EVENT-0055` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0055] | Major | Untested |
| 56 | `CON-EVENT-0056` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0056] | Major | Untested |
| 57 | `CON-EVENT-0057` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / SQL unavailable [CON-EVENT-0057] | Major | Untested |
| 58 | `CON-EVENT-0058` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0058] | Major | Untested |
| 59 | `CON-EVENT-0059` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0059] | Major | Untested |
| 60 | `CON-EVENT-0060` | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0060] | Major | Untested |
| 61 | `CON-EVENT-0061` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0061] | Major | Untested |
| 62 | `CON-EVENT-0062` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0062] | Major | Untested |
| 63 | `CON-EVENT-0063` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0063] | Major | Untested |
| 64 | `CON-EVENT-0064` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0064] | Major | Untested |
| 65 | `CON-EVENT-0065` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0065] | Major | Untested |
| 66 | `CON-EVENT-0066` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0066] | Major | Untested |
| 67 | `CON-EVENT-0067` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0067] | Major | Untested |
| 68 | `CON-EVENT-0068` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0068] | Major | Untested |
| 69 | `CON-EVENT-0069` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0069] | Major | Untested |
| 70 | `CON-EVENT-0070` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0070] | Major | Untested |
| 71 | `CON-EVENT-0071` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0071] | Major | Untested |
| 72 | `CON-EVENT-0072` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0072] | Major | Untested |
| 73 | `CON-EVENT-0073` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0073] | Major | Untested |
| 74 | `CON-EVENT-0074` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0074] | Major | Untested |
| 75 | `CON-EVENT-0075` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0075] | Major | Untested |
| 76 | `CON-EVENT-0076` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0076] | Major | Untested |
| 77 | `CON-EVENT-0077` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0077] | Major | Untested |
| 78 | `CON-EVENT-0078` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0078] | Major | Untested |
| 79 | `CON-EVENT-0079` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0079] | Major | Untested |
| 80 | `CON-EVENT-0080` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0080] | Major | Untested |
| 81 | `CON-EVENT-0081` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0081] | Major | Untested |
| 82 | `CON-EVENT-0082` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0082] | Major | Untested |
| 83 | `CON-EVENT-0083` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0083] | Major | Untested |
| 84 | `CON-EVENT-0084` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0084] | Major | Untested |
| 85 | `CON-EVENT-0085` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0085] | Major | Untested |
| 86 | `CON-EVENT-0086` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0086] | Major | Untested |
| 87 | `CON-EVENT-0087` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / SQL unavailable [CON-EVENT-0087] | Major | Untested |
| 88 | `CON-EVENT-0088` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0088] | Major | Untested |
| 89 | `CON-EVENT-0089` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0089] | Major | Untested |
| 90 | `CON-EVENT-0090` | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0090] | Major | Untested |
| 91 | `CON-EVENT-0091` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0091] | Major | Untested |
| 92 | `CON-EVENT-0092` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0092] | Major | Untested |
| 93 | `CON-EVENT-0093` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0093] | Major | Untested |
| 94 | `CON-EVENT-0094` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0094] | Major | Untested |
| 95 | `CON-EVENT-0095` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0095] | Major | Untested |
| 96 | `CON-EVENT-0096` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0096] | Major | Untested |
| 97 | `CON-EVENT-0097` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0097] | Major | Untested |
| 98 | `CON-EVENT-0098` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0098] | Major | Untested |
| 99 | `CON-EVENT-0099` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0099] | Major | Untested |
| 100 | `CON-EVENT-0100` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0100] | Major | Untested |
| 101 | `CON-EVENT-0101` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0101] | Major | Untested |
| 102 | `CON-EVENT-0102` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0102] | Major | Untested |
| 103 | `CON-EVENT-0103` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0103] | Major | Untested |
| 104 | `CON-EVENT-0104` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0104] | Major | Untested |
| 105 | `CON-EVENT-0105` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0105] | Major | Untested |
| 106 | `CON-EVENT-0106` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0106] | Major | Untested |
| 107 | `CON-EVENT-0107` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0107] | Major | Untested |
| 108 | `CON-EVENT-0108` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0108] | Major | Untested |
| 109 | `CON-EVENT-0109` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0109] | Major | Untested |
| 110 | `CON-EVENT-0110` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0110] | Major | Untested |
| 111 | `CON-EVENT-0111` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0111] | Major | Untested |
| 112 | `CON-EVENT-0112` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0112] | Major | Untested |
| 113 | `CON-EVENT-0113` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0113] | Major | Untested |
| 114 | `CON-EVENT-0114` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0114] | Major | Untested |
| 115 | `CON-EVENT-0115` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0115] | Major | Untested |
| 116 | `CON-EVENT-0116` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0116] | Major | Untested |
| 117 | `CON-EVENT-0117` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / SQL unavailable [CON-EVENT-0117] | Major | Untested |
| 118 | `CON-EVENT-0118` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0118] | Major | Untested |
| 119 | `CON-EVENT-0119` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0119] | Major | Untested |
| 120 | `CON-EVENT-0120` | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0120] | Major | Untested |
| 121 | `CON-EVENT-0121` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0121] | Major | Untested |
| 122 | `CON-EVENT-0122` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0122] | Major | Untested |
| 123 | `CON-EVENT-0123` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0123] | Major | Untested |
| 124 | `CON-EVENT-0124` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0124] | Major | Untested |
| 125 | `CON-EVENT-0125` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0125] | Major | Untested |
| 126 | `CON-EVENT-0126` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0126] | Major | Untested |
| 127 | `CON-EVENT-0127` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0127] | Major | Untested |
| 128 | `CON-EVENT-0128` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0128] | Major | Untested |
| 129 | `CON-EVENT-0129` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0129] | Major | Untested |
| 130 | `CON-EVENT-0130` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0130] | Major | Untested |
| 131 | `CON-EVENT-0131` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0131] | Major | Untested |
| 132 | `CON-EVENT-0132` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0132] | Major | Untested |
| 133 | `CON-EVENT-0133` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0133] | Major | Untested |
| 134 | `CON-EVENT-0134` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0134] | Major | Untested |
| 135 | `CON-EVENT-0135` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0135] | Major | Untested |
| 136 | `CON-EVENT-0136` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0136] | Major | Untested |
| 137 | `CON-EVENT-0137` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0137] | Major | Untested |
| 138 | `CON-EVENT-0138` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0138] | Major | Untested |
| 139 | `CON-EVENT-0139` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0139] | Major | Untested |
| 140 | `CON-EVENT-0140` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0140] | Major | Untested |
| 141 | `CON-EVENT-0141` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0141] | Major | Untested |
| 142 | `CON-EVENT-0142` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0142] | Major | Untested |
| 143 | `CON-EVENT-0143` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0143] | Major | Untested |
| 144 | `CON-EVENT-0144` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0144] | Major | Untested |
| 145 | `CON-EVENT-0145` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0145] | Major | Untested |
| 146 | `CON-EVENT-0146` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0146] | Major | Untested |
| 147 | `CON-EVENT-0147` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / SQL unavailable [CON-EVENT-0147] | Major | Untested |
| 148 | `CON-EVENT-0148` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0148] | Major | Untested |
| 149 | `CON-EVENT-0149` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0149] | Major | Untested |
| 150 | `CON-EVENT-0150` | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0150] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CON-EVENT-0001 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0001 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. CON-EVENT-0002 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0002 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. CON-EVENT-0003 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0003 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. CON-EVENT-0004 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0004 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / marker đã tồn tại / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. CON-EVENT-0005 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0005 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / marker đã tồn tại / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. CON-EVENT-0006 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0006 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / marker đã tồn tại / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. CON-EVENT-0007 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0007 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / event schema hiện hành / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. CON-EVENT-0008 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0008 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / event schema hiện hành / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. CON-EVENT-0009 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0009 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / event schema hiện hành / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. CON-EVENT-0010 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0010 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / payload thiếu trường / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. CON-EVENT-0011 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0011 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / payload thiếu trường / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. CON-EVENT-0012 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0012 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / payload thiếu trường / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. CON-EVENT-0013 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0013 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / broker không xác nhận / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. CON-EVENT-0014 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0014 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / broker không xác nhận / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. CON-EVENT-0015 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0015 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / broker không xác nhận / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. CON-EVENT-0016 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0016 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / duplicate EventId / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. CON-EVENT-0017 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0017 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / duplicate EventId / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. CON-EVENT-0018 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0018 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / duplicate EventId / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. CON-EVENT-0019 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0019 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / lỗi SQL giữa import / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. CON-EVENT-0020 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0020 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / lỗi SQL giữa import / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. CON-EVENT-0021 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0021 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / lỗi SQL giữa import / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. CON-EVENT-0022 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0022 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / SQL/Rabbit khôi phục / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. CON-EVENT-0023 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0023 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / SQL/Rabbit khôi phục / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. CON-EVENT-0024 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0024 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / SQL/Rabbit khôi phục / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. CON-EVENT-0025 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0025 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / contest không active / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. CON-EVENT-0026 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0026 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / contest không active / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. CON-EVENT-0027 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / SQL unavailable [CON-EVENT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0027 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / contest không active / SQL unavailable [CON-EVENT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / contest không active / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. CON-EVENT-0028 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0028 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / winner được công bố / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. CON-EVENT-0029 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0029 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / winner được công bố / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. CON-EVENT-0030 — Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0030 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [ImportAsync ContestLegacyImporter] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại ImportAsync ContestLegacyImporter với integration harness / winner được công bố / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi ImportAsync ContestLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: ImportAsync ContestLegacyImporter. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. CON-EVENT-0031 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0031 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. CON-EVENT-0032 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0032 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. CON-EVENT-0033 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0033 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. CON-EVENT-0034 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0034 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / marker đã tồn tại / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. CON-EVENT-0035 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0035 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / marker đã tồn tại / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. CON-EVENT-0036 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0036 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / marker đã tồn tại / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. CON-EVENT-0037 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0037 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / event schema hiện hành / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. CON-EVENT-0038 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0038 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / event schema hiện hành / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. CON-EVENT-0039 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0039 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / event schema hiện hành / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. CON-EVENT-0040 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0040 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / payload thiếu trường / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. CON-EVENT-0041 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0041 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / payload thiếu trường / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. CON-EVENT-0042 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0042 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / payload thiếu trường / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. CON-EVENT-0043 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0043 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / broker không xác nhận / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. CON-EVENT-0044 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0044 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / broker không xác nhận / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. CON-EVENT-0045 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0045 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / broker không xác nhận / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. CON-EVENT-0046 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0046 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / duplicate EventId / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. CON-EVENT-0047 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0047 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / duplicate EventId / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. CON-EVENT-0048 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0048 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / duplicate EventId / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. CON-EVENT-0049 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0049 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / lỗi SQL giữa import / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. CON-EVENT-0050 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0050 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / lỗi SQL giữa import / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. CON-EVENT-0051 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0051 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / lỗi SQL giữa import / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. CON-EVENT-0052 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0052 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / SQL/Rabbit khôi phục / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. CON-EVENT-0053 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0053 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / SQL/Rabbit khôi phục / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. CON-EVENT-0054 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0054 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / SQL/Rabbit khôi phục / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. CON-EVENT-0055 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0055 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / contest không active / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. CON-EVENT-0056 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0056 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / contest không active / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. CON-EVENT-0057 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / SQL unavailable [CON-EVENT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0057 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / contest không active / SQL unavailable [CON-EVENT-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / contest không active / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. CON-EVENT-0058 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0058 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / winner được công bố / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. CON-EVENT-0059 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0059 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / winner được công bố / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. CON-EVENT-0060 — Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0060 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [PublishBatchAsync ContestOutboxPublisher] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại PublishBatchAsync ContestOutboxPublisher với integration harness / winner được công bố / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi PublishBatchAsync ContestOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: PublishBatchAsync ContestOutboxPublisher. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. CON-EVENT-0061 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0061 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. CON-EVENT-0062 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0062 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. CON-EVENT-0063 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0063 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. CON-EVENT-0064 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0064 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / marker đã tồn tại / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. CON-EVENT-0065 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0065 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / marker đã tồn tại / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. CON-EVENT-0066 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0066 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / marker đã tồn tại / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. CON-EVENT-0067 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0067 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / event schema hiện hành / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. CON-EVENT-0068 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0068 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / event schema hiện hành / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. CON-EVENT-0069 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0069 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / event schema hiện hành / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. CON-EVENT-0070 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0070 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / payload thiếu trường / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. CON-EVENT-0071 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0071 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / payload thiếu trường / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. CON-EVENT-0072 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0072 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / payload thiếu trường / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. CON-EVENT-0073 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0073 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / broker không xác nhận / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. CON-EVENT-0074 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0074 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / broker không xác nhận / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. CON-EVENT-0075 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0075 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / broker không xác nhận / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. CON-EVENT-0076 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0076 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / duplicate EventId / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. CON-EVENT-0077 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0077 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / duplicate EventId / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. CON-EVENT-0078 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0078 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / duplicate EventId / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. CON-EVENT-0079 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0079 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / lỗi SQL giữa import / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. CON-EVENT-0080 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0080 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / lỗi SQL giữa import / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. CON-EVENT-0081 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0081 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / lỗi SQL giữa import / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. CON-EVENT-0082 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0082 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / SQL/Rabbit khôi phục / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. CON-EVENT-0083 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0083 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / SQL/Rabbit khôi phục / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. CON-EVENT-0084 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0084 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / SQL/Rabbit khôi phục / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. CON-EVENT-0085 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0085 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / contest không active / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. CON-EVENT-0086 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0086 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / contest không active / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. CON-EVENT-0087 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / SQL unavailable [CON-EVENT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0087 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / contest không active / SQL unavailable [CON-EVENT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / contest không active / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. CON-EVENT-0088 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0088 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / winner được công bố / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. CON-EVENT-0089 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0089 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / winner được công bố / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. CON-EVENT-0090 — Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0090 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Consume Contest event processor] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Consume Contest event processor với integration harness / winner được công bố / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Consume Contest event processor hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Consume Contest event processor. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. CON-EVENT-0091 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0091 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. CON-EVENT-0092 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0092 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. CON-EVENT-0093 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0093 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. CON-EVENT-0094 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0094 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / marker đã tồn tại / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. CON-EVENT-0095 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0095 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / marker đã tồn tại / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. CON-EVENT-0096 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0096 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / marker đã tồn tại / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. CON-EVENT-0097 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0097 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / event schema hiện hành / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. CON-EVENT-0098 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0098 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / event schema hiện hành / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. CON-EVENT-0099 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0099 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / event schema hiện hành / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. CON-EVENT-0100 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0100 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / payload thiếu trường / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. CON-EVENT-0101 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0101 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / payload thiếu trường / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. CON-EVENT-0102 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0102 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / payload thiếu trường / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. CON-EVENT-0103 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0103 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / broker không xác nhận / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. CON-EVENT-0104 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0104 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / broker không xác nhận / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. CON-EVENT-0105 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0105 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / broker không xác nhận / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. CON-EVENT-0106 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0106 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / duplicate EventId / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. CON-EVENT-0107 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0107 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / duplicate EventId / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. CON-EVENT-0108 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0108 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / duplicate EventId / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. CON-EVENT-0109 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0109 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / lỗi SQL giữa import / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. CON-EVENT-0110 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0110 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / lỗi SQL giữa import / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. CON-EVENT-0111 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0111 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / lỗi SQL giữa import / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. CON-EVENT-0112 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0112 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / SQL/Rabbit khôi phục / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. CON-EVENT-0113 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0113 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / SQL/Rabbit khôi phục / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. CON-EVENT-0114 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0114 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / SQL/Rabbit khôi phục / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. CON-EVENT-0115 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0115 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / contest không active / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. CON-EVENT-0116 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0116 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / contest không active / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. CON-EVENT-0117 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / SQL unavailable [CON-EVENT-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0117 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / contest không active / SQL unavailable [CON-EVENT-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / contest không active / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. CON-EVENT-0118 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0118 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / winner được công bố / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. CON-EVENT-0119 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0119 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / winner được công bố / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. CON-EVENT-0120 — Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0120 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Read projection contest/announcement projection] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Read projection contest/announcement projection với integration harness / winner được công bố / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Read projection contest/announcement projection hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Read projection contest/announcement projection. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 121. CON-EVENT-0121 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0121 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường [CON-EVENT-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / dữ liệu source có quan hệ đầy đủ / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 122. CON-EVENT-0122 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0122 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable [CON-EVENT-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / dữ liệu source có quan hệ đầy đủ / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 123. CON-EVENT-0123 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0123 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable [CON-EVENT-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / dữ liệu source có quan hệ đầy đủ / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy contest + entries + votes + announcements. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'dữ liệu source có quan hệ đầy đủ' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy contest + entries + votes + announcements. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | giữ ID/foreign-key và số lượng; marker import chỉ ghi khi transaction hoàn tất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 124. CON-EVENT-0124 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0124 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / dependencies bình thường [CON-EVENT-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / marker đã tồn tại / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 125. CON-EVENT-0125 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0125 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / Rabbit unavailable [CON-EVENT-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / marker đã tồn tại / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 126. CON-EVENT-0126 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0126 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / marker đã tồn tại / SQL unavailable [CON-EVENT-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / marker đã tồn tại / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: legacy import marker=complete. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'marker đã tồn tại' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: legacy import marker=complete. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | lần chạy lại không nhân đôi record. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 127. CON-EVENT-0127 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0127 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / dependencies bình thường [CON-EVENT-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / event schema hiện hành / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 128. CON-EVENT-0128 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0128 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / Rabbit unavailable [CON-EVENT-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / event schema hiện hành / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 129. CON-EVENT-0129 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0129 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / event schema hiện hành / SQL unavailable [CON-EVENT-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / event schema hiện hành / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'event schema hiện hành' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestCreated/WinnerAnnounced/VoteCasted envelope hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | event route đúng; consumer cập nhật projection/notification một lần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 130. CON-EVENT-0130 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0130 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / dependencies bình thường [CON-EVENT-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / payload thiếu trường / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 131. CON-EVENT-0131 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0131 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / Rabbit unavailable [CON-EVENT-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / payload thiếu trường / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 132. CON-EVENT-0132 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0132 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / payload thiếu trường / SQL unavailable [CON-EVENT-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / payload thiếu trường / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: event JSON thiếu required identifier. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'payload thiếu trường' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: event JSON thiếu required identifier. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | consumer không ghi projection sai; ghi log an toàn và áp dụng retry/DLQ policy đã cấu hình. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 133. CON-EVENT-0133 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0133 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / dependencies bình thường [CON-EVENT-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / broker không xác nhận / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 134. CON-EVENT-0134 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0134 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / Rabbit unavailable [CON-EVENT-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / broker không xác nhận / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 135. CON-EVENT-0135 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0135 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / broker không xác nhận / SQL unavailable [CON-EVENT-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / broker không xác nhận / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: publisher confirm timeout/NACK. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker không xác nhận' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: publisher confirm timeout/NACK. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | outbox giữ trạng thái chưa published, tăng attempt/error và được retry. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 136. CON-EVENT-0136 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0136 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / dependencies bình thường [CON-EVENT-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / duplicate EventId / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 137. CON-EVENT-0137 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0137 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / Rabbit unavailable [CON-EVENT-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / duplicate EventId / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 138. CON-EVENT-0138 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0138 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / duplicate EventId / SQL unavailable [CON-EVENT-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / duplicate EventId / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gửi cùng event hai lần. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'duplicate EventId' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gửi cùng event hai lần. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | idempotency ngăn side effect trùng theo consumer contract. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 139. CON-EVENT-0139 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0139 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / dependencies bình thường [CON-EVENT-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / lỗi SQL giữa import / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 140. CON-EVENT-0140 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0140 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / Rabbit unavailable [CON-EVENT-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / lỗi SQL giữa import / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 141. CON-EVENT-0141 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0141 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / lỗi SQL giữa import / SQL unavailable [CON-EVENT-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / lỗi SQL giữa import / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: gây lỗi trước khi marker được commit. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi SQL giữa import' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: gây lỗi trước khi marker được commit. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | rollback phần import; retry có thể chạy lại không tạo dữ liệu một phần. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 142. CON-EVENT-0142 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0142 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / dependencies bình thường [CON-EVENT-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / SQL/Rabbit khôi phục / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 143. CON-EVENT-0143 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0143 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / Rabbit unavailable [CON-EVENT-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / SQL/Rabbit khôi phục / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 144. CON-EVENT-0144 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0144 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / SQL/Rabbit khôi phục / SQL unavailable [CON-EVENT-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / SQL/Rabbit khôi phục / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: restart dependency sau một lần lỗi. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL/Rabbit khôi phục' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: restart dependency sau một lần lỗi. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | host tiếp tục xử lý pending record/event mà không bỏ mất. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 145. CON-EVENT-0145 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0145 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / dependencies bình thường [CON-EVENT-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / contest không active / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 146. CON-EVENT-0146 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0146 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / Rabbit unavailable [CON-EVENT-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / contest không active / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 147. CON-EVENT-0147 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / SQL unavailable [CON-EVENT-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0147 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / contest không active / SQL unavailable [CON-EVENT-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / contest không active / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: record IsActive=false. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'contest không active' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: record IsActive=false. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | không tạo ContestCreated event theo source hiện tại. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 148. CON-EVENT-0148 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0148 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / dependencies bình thường [CON-EVENT-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / winner được công bố / dependencies bình thường. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit available; queue durable. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (dependencies bình thường). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: SQL/Rabbit available; queue durable. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: published marker và consumer state đúng với một message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 149. CON-EVENT-0149 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0149 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / Rabbit unavailable [CON-EVENT-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / winner được công bố / Rabbit unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: publisher không mở channel được. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (Rabbit unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: publisher không mở channel được. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: worker retry; outbox record còn pending chưa đánh dấu PublishedAtUtc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 150. CON-EVENT-0150 — Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | CON-EVENT-0150 |
| 3 | **Tên kiểm thử** | Import contest và phát outbox/event contest [Recover SQL/Rabbit restart] — integration harness / winner được công bố / SQL unavailable [CON-EVENT-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Import contest và phát outbox/event contest tại Recover SQL/Rabbit restart với integration harness / winner được công bố / SQL unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fetch/mark outbox thất bại. 2) Cấu hình actor/context integration harness và message/request: ContestWinnerAnnouncedEvent hợp lệ. 3) Gọi Recover SQL/Rabbit restart hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'winner được công bố' (SQL unavailable). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: fixture/harness không dùng HTTP token. Request: ContestWinnerAnnouncedEvent hợp lệ. Fixture/precondition: fetch/mark outbox thất bại. Route/action: Recover SQL/Rabbit restart. |
| 8 | **Kết quả mong đợi** | notification/event payload chứa contest và winner ID chính xác. Fixture assertion: không xác nhận message đã publish khi state SQL không lưu được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/contest/Services/ContestLegacyImporter.cs; ContestOutboxPublisher; ContestApplicationService; shared event contracts. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
