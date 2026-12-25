# MED-BOUNDARY — Biên tên file/size/kind

- **Service / Thư mục:** `07-media` — Media Upload
- **Mã nguồn đối chiếu:** `services/media/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `MED-BOUNDARY-0001` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider configured [MED-BOUNDARY-0001] | Major | Untested |
| 2 | `MED-BOUNDARY-0002` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0002] | Major | Untested |
| 3 | `MED-BOUNDARY-0003` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0003] | Major | Untested |
| 4 | `MED-BOUNDARY-0004` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0004] | Major | Untested |
| 5 | `MED-BOUNDARY-0005` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0005] | Major | Untested |
| 6 | `MED-BOUNDARY-0006` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider configured [MED-BOUNDARY-0006] | Major | Untested |
| 7 | `MED-BOUNDARY-0007` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0007] | Major | Untested |
| 8 | `MED-BOUNDARY-0008` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0008] | Major | Untested |
| 9 | `MED-BOUNDARY-0009` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0009] | Major | Untested |
| 10 | `MED-BOUNDARY-0010` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0010] | Major | Untested |
| 11 | `MED-BOUNDARY-0011` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider configured [MED-BOUNDARY-0011] | Major | Untested |
| 12 | `MED-BOUNDARY-0012` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0012] | Major | Untested |
| 13 | `MED-BOUNDARY-0013` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0013] | Major | Untested |
| 14 | `MED-BOUNDARY-0014` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0014] | Major | Untested |
| 15 | `MED-BOUNDARY-0015` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0015] | Major | Untested |
| 16 | `MED-BOUNDARY-0016` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider configured [MED-BOUNDARY-0016] | Major | Untested |
| 17 | `MED-BOUNDARY-0017` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider unavailable [MED-BOUNDARY-0017] | Major | Untested |
| 18 | `MED-BOUNDARY-0018` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL ready [MED-BOUNDARY-0018] | Major | Untested |
| 19 | `MED-BOUNDARY-0019` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL failure [MED-BOUNDARY-0019] | Major | Untested |
| 20 | `MED-BOUNDARY-0020` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / same file name exists [MED-BOUNDARY-0020] | Major | Untested |
| 21 | `MED-BOUNDARY-0021` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0021] | Major | Untested |
| 22 | `MED-BOUNDARY-0022` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0022] | Major | Untested |
| 23 | `MED-BOUNDARY-0023` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0023] | Major | Untested |
| 24 | `MED-BOUNDARY-0024` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0024] | Major | Untested |
| 25 | `MED-BOUNDARY-0025` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0025] | Major | Untested |
| 26 | `MED-BOUNDARY-0026` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0026] | Major | Untested |
| 27 | `MED-BOUNDARY-0027` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0027] | Major | Untested |
| 28 | `MED-BOUNDARY-0028` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0028] | Major | Untested |
| 29 | `MED-BOUNDARY-0029` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0029] | Major | Untested |
| 30 | `MED-BOUNDARY-0030` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0030] | Major | Untested |
| 31 | `MED-BOUNDARY-0031` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider configured [MED-BOUNDARY-0031] | Major | Untested |
| 32 | `MED-BOUNDARY-0032` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider unavailable [MED-BOUNDARY-0032] | Major | Untested |
| 33 | `MED-BOUNDARY-0033` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL ready [MED-BOUNDARY-0033] | Major | Untested |
| 34 | `MED-BOUNDARY-0034` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL failure [MED-BOUNDARY-0034] | Major | Untested |
| 35 | `MED-BOUNDARY-0035` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / same file name exists [MED-BOUNDARY-0035] | Major | Untested |
| 36 | `MED-BOUNDARY-0036` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0036] | Major | Untested |
| 37 | `MED-BOUNDARY-0037` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0037] | Major | Untested |
| 38 | `MED-BOUNDARY-0038` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0038] | Major | Untested |
| 39 | `MED-BOUNDARY-0039` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0039] | Major | Untested |
| 40 | `MED-BOUNDARY-0040` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0040] | Major | Untested |
| 41 | `MED-BOUNDARY-0041` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0041] | Major | Untested |
| 42 | `MED-BOUNDARY-0042` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0042] | Major | Untested |
| 43 | `MED-BOUNDARY-0043` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0043] | Major | Untested |
| 44 | `MED-BOUNDARY-0044` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0044] | Major | Untested |
| 45 | `MED-BOUNDARY-0045` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0045] | Major | Untested |
| 46 | `MED-BOUNDARY-0046` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0046] | Major | Untested |
| 47 | `MED-BOUNDARY-0047` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0047] | Major | Untested |
| 48 | `MED-BOUNDARY-0048` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0048] | Major | Untested |
| 49 | `MED-BOUNDARY-0049` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0049] | Major | Untested |
| 50 | `MED-BOUNDARY-0050` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0050] | Major | Untested |
| 51 | `MED-BOUNDARY-0051` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider configured [MED-BOUNDARY-0051] | Major | Untested |
| 52 | `MED-BOUNDARY-0052` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0052] | Major | Untested |
| 53 | `MED-BOUNDARY-0053` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0053] | Major | Untested |
| 54 | `MED-BOUNDARY-0054` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0054] | Major | Untested |
| 55 | `MED-BOUNDARY-0055` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0055] | Major | Untested |
| 56 | `MED-BOUNDARY-0056` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider configured [MED-BOUNDARY-0056] | Major | Untested |
| 57 | `MED-BOUNDARY-0057` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0057] | Major | Untested |
| 58 | `MED-BOUNDARY-0058` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0058] | Major | Untested |
| 59 | `MED-BOUNDARY-0059` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0059] | Major | Untested |
| 60 | `MED-BOUNDARY-0060` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0060] | Major | Untested |
| 61 | `MED-BOUNDARY-0061` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider configured [MED-BOUNDARY-0061] | Major | Untested |
| 62 | `MED-BOUNDARY-0062` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0062] | Major | Untested |
| 63 | `MED-BOUNDARY-0063` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0063] | Major | Untested |
| 64 | `MED-BOUNDARY-0064` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0064] | Major | Untested |
| 65 | `MED-BOUNDARY-0065` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0065] | Major | Untested |
| 66 | `MED-BOUNDARY-0066` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider configured [MED-BOUNDARY-0066] | Major | Untested |
| 67 | `MED-BOUNDARY-0067` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider unavailable [MED-BOUNDARY-0067] | Major | Untested |
| 68 | `MED-BOUNDARY-0068` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL ready [MED-BOUNDARY-0068] | Major | Untested |
| 69 | `MED-BOUNDARY-0069` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL failure [MED-BOUNDARY-0069] | Major | Untested |
| 70 | `MED-BOUNDARY-0070` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / same file name exists [MED-BOUNDARY-0070] | Major | Untested |
| 71 | `MED-BOUNDARY-0071` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0071] | Major | Untested |
| 72 | `MED-BOUNDARY-0072` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0072] | Major | Untested |
| 73 | `MED-BOUNDARY-0073` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0073] | Major | Untested |
| 74 | `MED-BOUNDARY-0074` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0074] | Major | Untested |
| 75 | `MED-BOUNDARY-0075` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0075] | Major | Untested |
| 76 | `MED-BOUNDARY-0076` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0076] | Major | Untested |
| 77 | `MED-BOUNDARY-0077` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0077] | Major | Untested |
| 78 | `MED-BOUNDARY-0078` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0078] | Major | Untested |
| 79 | `MED-BOUNDARY-0079` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0079] | Major | Untested |
| 80 | `MED-BOUNDARY-0080` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0080] | Major | Untested |
| 81 | `MED-BOUNDARY-0081` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider configured [MED-BOUNDARY-0081] | Major | Untested |
| 82 | `MED-BOUNDARY-0082` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider unavailable [MED-BOUNDARY-0082] | Major | Untested |
| 83 | `MED-BOUNDARY-0083` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL ready [MED-BOUNDARY-0083] | Major | Untested |
| 84 | `MED-BOUNDARY-0084` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL failure [MED-BOUNDARY-0084] | Major | Untested |
| 85 | `MED-BOUNDARY-0085` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / same file name exists [MED-BOUNDARY-0085] | Major | Untested |
| 86 | `MED-BOUNDARY-0086` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0086] | Major | Untested |
| 87 | `MED-BOUNDARY-0087` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0087] | Major | Untested |
| 88 | `MED-BOUNDARY-0088` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0088] | Major | Untested |
| 89 | `MED-BOUNDARY-0089` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0089] | Major | Untested |
| 90 | `MED-BOUNDARY-0090` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0090] | Major | Untested |
| 91 | `MED-BOUNDARY-0091` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0091] | Major | Untested |
| 92 | `MED-BOUNDARY-0092` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0092] | Major | Untested |
| 93 | `MED-BOUNDARY-0093` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0093] | Major | Untested |
| 94 | `MED-BOUNDARY-0094` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0094] | Major | Untested |
| 95 | `MED-BOUNDARY-0095` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0095] | Major | Untested |
| 96 | `MED-BOUNDARY-0096` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0096] | Major | Untested |
| 97 | `MED-BOUNDARY-0097` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0097] | Major | Untested |
| 98 | `MED-BOUNDARY-0098` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0098] | Major | Untested |
| 99 | `MED-BOUNDARY-0099` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0099] | Major | Untested |
| 100 | `MED-BOUNDARY-0100` | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. MED-BOUNDARY-0001 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider configured [MED-BOUNDARY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0001 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider configured [MED-BOUNDARY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=1 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. MED-BOUNDARY-0002 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0002 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=1 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('FileName=1 ký tự') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. MED-BOUNDARY-0003 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0003 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=1 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. MED-BOUNDARY-0004 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0004 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=1 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. MED-BOUNDARY-0005 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0005 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=1 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. MED-BOUNDARY-0006 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider configured [MED-BOUNDARY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0006 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider configured [MED-BOUNDARY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=255 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. MED-BOUNDARY-0007 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0007 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=255 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('FileName=255 ký tự') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. MED-BOUNDARY-0008 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0008 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=255 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. MED-BOUNDARY-0009 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0009 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=255 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. MED-BOUNDARY-0010 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0010 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=255 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. MED-BOUNDARY-0011 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider configured [MED-BOUNDARY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0011 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider configured [MED-BOUNDARY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. MED-BOUNDARY-0012 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0012 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=256 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. MED-BOUNDARY-0013 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0013 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=256 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. MED-BOUNDARY-0014 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0014 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=256 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. MED-BOUNDARY-0015 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0015 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / FileName=256 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. MED-BOUNDARY-0016 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider configured [MED-BOUNDARY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0016 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider configured [MED-BOUNDARY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=1 byte / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. MED-BOUNDARY-0017 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider unavailable [MED-BOUNDARY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0017 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / provider unavailable [MED-BOUNDARY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=1 byte / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('Size=1 byte') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. MED-BOUNDARY-0018 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL ready [MED-BOUNDARY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0018 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL ready [MED-BOUNDARY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=1 byte / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. MED-BOUNDARY-0019 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL failure [MED-BOUNDARY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0019 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / SQL failure [MED-BOUNDARY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=1 byte / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. MED-BOUNDARY-0020 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / same file name exists [MED-BOUNDARY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0020 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=1 byte / same file name exists [MED-BOUNDARY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=1 byte / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. MED-BOUNDARY-0021 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0021 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB (104857600) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. MED-BOUNDARY-0022 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0022 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB (104857600) / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('Size=100 MiB (104857600)') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. MED-BOUNDARY-0023 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0023 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB (104857600) / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. MED-BOUNDARY-0024 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0024 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB (104857600) / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. MED-BOUNDARY-0025 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0025 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB (104857600) / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. MED-BOUNDARY-0026 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0026 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB + 1 (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. MED-BOUNDARY-0027 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0027 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB + 1 (104857601) / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. MED-BOUNDARY-0028 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0028 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB + 1 (104857601) / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. MED-BOUNDARY-0029 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0029 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB + 1 (104857601) / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. MED-BOUNDARY-0030 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0030 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / Size=100 MiB + 1 (104857601) / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. MED-BOUNDARY-0031 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider configured [MED-BOUNDARY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0031 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider configured [MED-BOUNDARY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType trống / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType trống' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. MED-BOUNDARY-0032 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider unavailable [MED-BOUNDARY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0032 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / provider unavailable [MED-BOUNDARY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType trống / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType trống' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. MED-BOUNDARY-0033 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL ready [MED-BOUNDARY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0033 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL ready [MED-BOUNDARY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType trống / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType trống' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. MED-BOUNDARY-0034 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL failure [MED-BOUNDARY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0034 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / SQL failure [MED-BOUNDARY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType trống / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType trống' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. MED-BOUNDARY-0035 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / same file name exists [MED-BOUNDARY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0035 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType trống / same file name exists [MED-BOUNDARY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType trống / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType trống' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. MED-BOUNDARY-0036 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0036 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (provider configured): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. MED-BOUNDARY-0037 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0037 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('ContentType dài 100 ký tự không thuộc allowlist') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. MED-BOUNDARY-0038 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0038 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (SQL ready): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. MED-BOUNDARY-0039 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0039 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (SQL failure): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. MED-BOUNDARY-0040 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0040 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 100 ký tự không thuộc allowlist / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (same file name exists): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. MED-BOUNDARY-0041 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0041 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 101 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. MED-BOUNDARY-0042 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0042 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 101 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. MED-BOUNDARY-0043 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0043 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 101 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. MED-BOUNDARY-0044 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0044 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 101 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. MED-BOUNDARY-0045 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0045 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / ContentType dài 101 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. MED-BOUNDARY-0046 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0046 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / kind viết hoa 'IMAGE' / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. MED-BOUNDARY-0047 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0047 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / kind viết hoa 'IMAGE' / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('kind viết hoa 'IMAGE'') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. MED-BOUNDARY-0048 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0048 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / kind viết hoa 'IMAGE' / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. MED-BOUNDARY-0049 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0049 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / kind viết hoa 'IMAGE' / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. MED-BOUNDARY-0050 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0050 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Member còn hạn / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Member còn hạn / kind viết hoa 'IMAGE' / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. MED-BOUNDARY-0051 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider configured [MED-BOUNDARY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0051 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider configured [MED-BOUNDARY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=1 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. MED-BOUNDARY-0052 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0052 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / provider unavailable [MED-BOUNDARY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=1 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('FileName=1 ký tự') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. MED-BOUNDARY-0053 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0053 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL ready [MED-BOUNDARY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=1 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. MED-BOUNDARY-0054 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0054 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / SQL failure [MED-BOUNDARY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=1 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. MED-BOUNDARY-0055 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0055 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=1 ký tự / same file name exists [MED-BOUNDARY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=1 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=1 ký tự': fileName="a", contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a", contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=1 ký tự', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. MED-BOUNDARY-0056 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider configured [MED-BOUNDARY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0056 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider configured [MED-BOUNDARY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=255 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. MED-BOUNDARY-0057 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0057 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / provider unavailable [MED-BOUNDARY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=255 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('FileName=255 ký tự') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. MED-BOUNDARY-0058 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0058 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL ready [MED-BOUNDARY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=255 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. MED-BOUNDARY-0059 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0059 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / SQL failure [MED-BOUNDARY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=255 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. MED-BOUNDARY-0060 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0060 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=255 ký tự / same file name exists [MED-BOUNDARY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=255 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=255 ký tự': fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",255), contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('FileName=255 ký tự', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. MED-BOUNDARY-0061 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider configured [MED-BOUNDARY-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0061 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider configured [MED-BOUNDARY-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=256 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. MED-BOUNDARY-0062 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0062 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / provider unavailable [MED-BOUNDARY-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=256 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. MED-BOUNDARY-0063 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0063 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL ready [MED-BOUNDARY-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=256 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. MED-BOUNDARY-0064 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0064 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / SQL failure [MED-BOUNDARY-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=256 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. MED-BOUNDARY-0065 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0065 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / FileName=256 ký tự / same file name exists [MED-BOUNDARY-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / FileName=256 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'FileName=256 ký tự': fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName=repeat("a",256), contentType="image/webp", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'FileName=256 ký tự' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. MED-BOUNDARY-0066 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider configured [MED-BOUNDARY-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0066 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider configured [MED-BOUNDARY-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=1 byte / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. MED-BOUNDARY-0067 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider unavailable [MED-BOUNDARY-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0067 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / provider unavailable [MED-BOUNDARY-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=1 byte / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('Size=1 byte') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. MED-BOUNDARY-0068 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL ready [MED-BOUNDARY-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0068 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL ready [MED-BOUNDARY-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=1 byte / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. MED-BOUNDARY-0069 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL failure [MED-BOUNDARY-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0069 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / SQL failure [MED-BOUNDARY-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=1 byte / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. MED-BOUNDARY-0070 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / same file name exists [MED-BOUNDARY-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0070 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=1 byte / same file name exists [MED-BOUNDARY-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=1 byte / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=1 byte': fileName="a.webp", contentType="image/webp", size=1, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=1 byte', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. MED-BOUNDARY-0071 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0071 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider configured [MED-BOUNDARY-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB (104857600) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. MED-BOUNDARY-0072 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0072 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / provider unavailable [MED-BOUNDARY-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB (104857600) / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('Size=100 MiB (104857600)') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. MED-BOUNDARY-0073 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0073 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL ready [MED-BOUNDARY-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB (104857600) / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. MED-BOUNDARY-0074 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0074 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / SQL failure [MED-BOUNDARY-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB (104857600) / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. MED-BOUNDARY-0075 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0075 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB (104857600) / same file name exists [MED-BOUNDARY-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB (104857600) / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB (104857600)': fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857600, kind="video". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('Size=100 MiB (104857600)', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. MED-BOUNDARY-0076 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0076 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider configured [MED-BOUNDARY-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB + 1 (104857601) / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. MED-BOUNDARY-0077 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0077 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / provider unavailable [MED-BOUNDARY-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB + 1 (104857601) / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. MED-BOUNDARY-0078 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0078 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL ready [MED-BOUNDARY-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB + 1 (104857601) / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. MED-BOUNDARY-0079 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0079 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / SQL failure [MED-BOUNDARY-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB + 1 (104857601) / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. MED-BOUNDARY-0080 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0080 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / Size=100 MiB + 1 (104857601) / same file name exists [MED-BOUNDARY-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / Size=100 MiB + 1 (104857601) / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'Size=100 MiB + 1 (104857601)': fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="v.mp4", contentType="video/mp4", size=104857601, kind="video". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'Size=100 MiB + 1 (104857601)' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. MED-BOUNDARY-0081 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider configured [MED-BOUNDARY-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0081 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider configured [MED-BOUNDARY-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType trống / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType trống' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. MED-BOUNDARY-0082 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider unavailable [MED-BOUNDARY-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0082 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / provider unavailable [MED-BOUNDARY-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType trống / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType trống' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. MED-BOUNDARY-0083 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL ready [MED-BOUNDARY-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0083 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL ready [MED-BOUNDARY-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType trống / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType trống' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. MED-BOUNDARY-0084 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL failure [MED-BOUNDARY-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0084 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / SQL failure [MED-BOUNDARY-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType trống / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType trống' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. MED-BOUNDARY-0085 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / same file name exists [MED-BOUNDARY-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0085 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType trống / same file name exists [MED-BOUNDARY-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType trống / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType trống': fileName="a.webp", contentType="", size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="", size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType trống' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. MED-BOUNDARY-0086 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0086 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider configured [MED-BOUNDARY-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 100 ký tự không thuộc allowlist / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (provider configured): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. MED-BOUNDARY-0087 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0087 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable [MED-BOUNDARY-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 100 ký tự không thuộc allowlist / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('ContentType dài 100 ký tự không thuộc allowlist') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. MED-BOUNDARY-0088 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0088 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL ready [MED-BOUNDARY-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (SQL ready): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. MED-BOUNDARY-0089 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0089 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL failure [MED-BOUNDARY-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 100 ký tự không thuộc allowlist / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (SQL failure): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. MED-BOUNDARY-0090 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0090 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 100 ký tự không thuộc allowlist / same file name exists [MED-BOUNDARY-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 100 ký tự không thuộc allowlist / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 100 ký tự không thuộc allowlist': fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",100), size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 100 ký tự không thuộc allowlist' (same file name exists): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. MED-BOUNDARY-0091 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0091 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider configured [MED-BOUNDARY-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 101 ký tự / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (provider configured): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. MED-BOUNDARY-0092 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0092 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / provider unavailable [MED-BOUNDARY-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 101 ký tự / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (provider unavailable): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. MED-BOUNDARY-0093 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0093 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL ready [MED-BOUNDARY-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 101 ký tự / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (SQL ready): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. MED-BOUNDARY-0094 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0094 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / SQL failure [MED-BOUNDARY-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 101 ký tự / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (SQL failure): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. MED-BOUNDARY-0095 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0095 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / ContentType dài 101 ký tự / same file name exists [MED-BOUNDARY-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / ContentType dài 101 ký tự / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'ContentType dài 101 ký tự': fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.bin", contentType=repeat("a",101), size=1024, kind="image". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'ContentType dài 101 ký tự' (same file name exists): ASP.NET Core ModelState chặn ngay ở biên với HTTP 400 Bad Request; không gọi Cloudinary và không ghi UploadTickets. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. MED-BOUNDARY-0096 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0096 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider configured [MED-BOUNDARY-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / kind viết hoa 'IMAGE' / provider configured. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider configured'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'provider configured'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ trả 200 kèm ticket; biên vi phạm trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. MED-BOUNDARY-0097 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0097 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / provider unavailable [MED-BOUNDARY-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / kind viết hoa 'IMAGE' / provider unavailable. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary chưa cấu hình (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider unavailable'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary chưa cấu hình (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('kind viết hoa 'IMAGE'') khi Cloudinary chưa cấu hình (provider unavailable): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. MED-BOUNDARY-0098 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0098 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL ready [MED-BOUNDARY-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / kind viết hoa 'IMAGE' / SQL ready. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL ready'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary & SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'SQL ready'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ lưu đúng 1 UploadTicket vào MediaDbContext). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. MED-BOUNDARY-0099 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0099 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / SQL failure [MED-BOUNDARY-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / kind viết hoa 'IMAGE' / SQL failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL failure'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: Cloudinary sẵn sàng nhưng SaveChangesAsync ném lỗi SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'') nhưng gặp lỗi ghi SQL (SQL failure): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. MED-BOUNDARY-0100 — Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | MED-BOUNDARY-0100 |
| 3 | **Tên kiểm thử** | Boundary tên file, content type, size và kind [POST /api/media/upload-ticket] — Admin / kind viết hoa 'IMAGE' / same file name exists [MED-BOUNDARY-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Boundary tên file, content type, size và kind tại POST /api/media/upload-ticket với Admin / kind viết hoa 'IMAGE' / same file name exists. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: đã có ticket trước đó dùng cùng fileName. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'kind viết hoa 'IMAGE'': fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'same file name exists'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: fileName="a.webp", contentType="image/webp", size=1024, kind="IMAGE". Fixture/precondition: đã có ticket trước đó dùng cùng fileName. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('kind viết hoa 'IMAGE'', 'same file name exists'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (biên hợp lệ tạo TicketId & PublicId độc lập không xung đột). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/DTOs/MediaUploadDtos.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
