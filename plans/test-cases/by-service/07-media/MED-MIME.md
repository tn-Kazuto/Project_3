# MED-MIME — Ma trận MIME type

- **Service / Thư mục:** `07-media` — Media Upload
- **Mã nguồn đối chiếu:** `services/media/`
- **Tổng số test case:** **120** (`Critical`: 0 · `Major`: 120 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `MED-MIME-0001` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider available [MED-MIME-0001] | Major | Untested |
| 2 | `MED-MIME-0002` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider absent [MED-MIME-0002] | Major | Untested |
| 3 | `MED-MIME-0003` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write available [MED-MIME-0003] | Major | Untested |
| 4 | `MED-MIME-0004` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write fails [MED-MIME-0004] | Major | Untested |
| 5 | `MED-MIME-0005` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / fresh ticket IDs [MED-MIME-0005] | Major | Untested |
| 6 | `MED-MIME-0006` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / duplicate filename [MED-MIME-0006] | Major | Untested |
| 7 | `MED-MIME-0007` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider available [MED-MIME-0007] | Major | Untested |
| 8 | `MED-MIME-0008` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider absent [MED-MIME-0008] | Major | Untested |
| 9 | `MED-MIME-0009` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write available [MED-MIME-0009] | Major | Untested |
| 10 | `MED-MIME-0010` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write fails [MED-MIME-0010] | Major | Untested |
| 11 | `MED-MIME-0011` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / fresh ticket IDs [MED-MIME-0011] | Major | Untested |
| 12 | `MED-MIME-0012` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / duplicate filename [MED-MIME-0012] | Major | Untested |
| 13 | `MED-MIME-0013` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider available [MED-MIME-0013] | Major | Untested |
| 14 | `MED-MIME-0014` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider absent [MED-MIME-0014] | Major | Untested |
| 15 | `MED-MIME-0015` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write available [MED-MIME-0015] | Major | Untested |
| 16 | `MED-MIME-0016` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write fails [MED-MIME-0016] | Major | Untested |
| 17 | `MED-MIME-0017` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / fresh ticket IDs [MED-MIME-0017] | Major | Untested |
| 18 | `MED-MIME-0018` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / duplicate filename [MED-MIME-0018] | Major | Untested |
| 19 | `MED-MIME-0019` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider available [MED-MIME-0019] | Major | Untested |
| 20 | `MED-MIME-0020` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider absent [MED-MIME-0020] | Major | Untested |
| 21 | `MED-MIME-0021` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write available [MED-MIME-0021] | Major | Untested |
| 22 | `MED-MIME-0022` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write fails [MED-MIME-0022] | Major | Untested |
| 23 | `MED-MIME-0023` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / fresh ticket IDs [MED-MIME-0023] | Major | Untested |
| 24 | `MED-MIME-0024` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / duplicate filename [MED-MIME-0024] | Major | Untested |
| 25 | `MED-MIME-0025` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider available [MED-MIME-0025] | Major | Untested |
| 26 | `MED-MIME-0026` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider absent [MED-MIME-0026] | Major | Untested |
| 27 | `MED-MIME-0027` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write available [MED-MIME-0027] | Major | Untested |
| 28 | `MED-MIME-0028` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write fails [MED-MIME-0028] | Major | Untested |
| 29 | `MED-MIME-0029` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / fresh ticket IDs [MED-MIME-0029] | Major | Untested |
| 30 | `MED-MIME-0030` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / duplicate filename [MED-MIME-0030] | Major | Untested |
| 31 | `MED-MIME-0031` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider available [MED-MIME-0031] | Major | Untested |
| 32 | `MED-MIME-0032` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider absent [MED-MIME-0032] | Major | Untested |
| 33 | `MED-MIME-0033` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write available [MED-MIME-0033] | Major | Untested |
| 34 | `MED-MIME-0034` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write fails [MED-MIME-0034] | Major | Untested |
| 35 | `MED-MIME-0035` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / fresh ticket IDs [MED-MIME-0035] | Major | Untested |
| 36 | `MED-MIME-0036` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / duplicate filename [MED-MIME-0036] | Major | Untested |
| 37 | `MED-MIME-0037` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider available [MED-MIME-0037] | Major | Untested |
| 38 | `MED-MIME-0038` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider absent [MED-MIME-0038] | Major | Untested |
| 39 | `MED-MIME-0039` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write available [MED-MIME-0039] | Major | Untested |
| 40 | `MED-MIME-0040` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write fails [MED-MIME-0040] | Major | Untested |
| 41 | `MED-MIME-0041` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / fresh ticket IDs [MED-MIME-0041] | Major | Untested |
| 42 | `MED-MIME-0042` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / duplicate filename [MED-MIME-0042] | Major | Untested |
| 43 | `MED-MIME-0043` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider available [MED-MIME-0043] | Major | Untested |
| 44 | `MED-MIME-0044` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider absent [MED-MIME-0044] | Major | Untested |
| 45 | `MED-MIME-0045` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write available [MED-MIME-0045] | Major | Untested |
| 46 | `MED-MIME-0046` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write fails [MED-MIME-0046] | Major | Untested |
| 47 | `MED-MIME-0047` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / fresh ticket IDs [MED-MIME-0047] | Major | Untested |
| 48 | `MED-MIME-0048` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / duplicate filename [MED-MIME-0048] | Major | Untested |
| 49 | `MED-MIME-0049` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0049] | Major | Untested |
| 50 | `MED-MIME-0050` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0050] | Major | Untested |
| 51 | `MED-MIME-0051` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0051] | Major | Untested |
| 52 | `MED-MIME-0052` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0052] | Major | Untested |
| 53 | `MED-MIME-0053` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0053] | Major | Untested |
| 54 | `MED-MIME-0054` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0054] | Major | Untested |
| 55 | `MED-MIME-0055` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider available [MED-MIME-0055] | Major | Untested |
| 56 | `MED-MIME-0056` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider absent [MED-MIME-0056] | Major | Untested |
| 57 | `MED-MIME-0057` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write available [MED-MIME-0057] | Major | Untested |
| 58 | `MED-MIME-0058` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write fails [MED-MIME-0058] | Major | Untested |
| 59 | `MED-MIME-0059` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / fresh ticket IDs [MED-MIME-0059] | Major | Untested |
| 60 | `MED-MIME-0060` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / duplicate filename [MED-MIME-0060] | Major | Untested |
| 61 | `MED-MIME-0061` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider available [MED-MIME-0061] | Major | Untested |
| 62 | `MED-MIME-0062` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider absent [MED-MIME-0062] | Major | Untested |
| 63 | `MED-MIME-0063` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write available [MED-MIME-0063] | Major | Untested |
| 64 | `MED-MIME-0064` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write fails [MED-MIME-0064] | Major | Untested |
| 65 | `MED-MIME-0065` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / fresh ticket IDs [MED-MIME-0065] | Major | Untested |
| 66 | `MED-MIME-0066` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / duplicate filename [MED-MIME-0066] | Major | Untested |
| 67 | `MED-MIME-0067` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider available [MED-MIME-0067] | Major | Untested |
| 68 | `MED-MIME-0068` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider absent [MED-MIME-0068] | Major | Untested |
| 69 | `MED-MIME-0069` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write available [MED-MIME-0069] | Major | Untested |
| 70 | `MED-MIME-0070` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write fails [MED-MIME-0070] | Major | Untested |
| 71 | `MED-MIME-0071` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / fresh ticket IDs [MED-MIME-0071] | Major | Untested |
| 72 | `MED-MIME-0072` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / duplicate filename [MED-MIME-0072] | Major | Untested |
| 73 | `MED-MIME-0073` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider available [MED-MIME-0073] | Major | Untested |
| 74 | `MED-MIME-0074` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider absent [MED-MIME-0074] | Major | Untested |
| 75 | `MED-MIME-0075` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write available [MED-MIME-0075] | Major | Untested |
| 76 | `MED-MIME-0076` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write fails [MED-MIME-0076] | Major | Untested |
| 77 | `MED-MIME-0077` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / fresh ticket IDs [MED-MIME-0077] | Major | Untested |
| 78 | `MED-MIME-0078` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / duplicate filename [MED-MIME-0078] | Major | Untested |
| 79 | `MED-MIME-0079` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider available [MED-MIME-0079] | Major | Untested |
| 80 | `MED-MIME-0080` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider absent [MED-MIME-0080] | Major | Untested |
| 81 | `MED-MIME-0081` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write available [MED-MIME-0081] | Major | Untested |
| 82 | `MED-MIME-0082` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write fails [MED-MIME-0082] | Major | Untested |
| 83 | `MED-MIME-0083` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / fresh ticket IDs [MED-MIME-0083] | Major | Untested |
| 84 | `MED-MIME-0084` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / duplicate filename [MED-MIME-0084] | Major | Untested |
| 85 | `MED-MIME-0085` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider available [MED-MIME-0085] | Major | Untested |
| 86 | `MED-MIME-0086` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider absent [MED-MIME-0086] | Major | Untested |
| 87 | `MED-MIME-0087` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write available [MED-MIME-0087] | Major | Untested |
| 88 | `MED-MIME-0088` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write fails [MED-MIME-0088] | Major | Untested |
| 89 | `MED-MIME-0089` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / fresh ticket IDs [MED-MIME-0089] | Major | Untested |
| 90 | `MED-MIME-0090` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / duplicate filename [MED-MIME-0090] | Major | Untested |
| 91 | `MED-MIME-0091` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider available [MED-MIME-0091] | Major | Untested |
| 92 | `MED-MIME-0092` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider absent [MED-MIME-0092] | Major | Untested |
| 93 | `MED-MIME-0093` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write available [MED-MIME-0093] | Major | Untested |
| 94 | `MED-MIME-0094` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write fails [MED-MIME-0094] | Major | Untested |
| 95 | `MED-MIME-0095` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / fresh ticket IDs [MED-MIME-0095] | Major | Untested |
| 96 | `MED-MIME-0096` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / duplicate filename [MED-MIME-0096] | Major | Untested |
| 97 | `MED-MIME-0097` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider available [MED-MIME-0097] | Major | Untested |
| 98 | `MED-MIME-0098` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider absent [MED-MIME-0098] | Major | Untested |
| 99 | `MED-MIME-0099` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write available [MED-MIME-0099] | Major | Untested |
| 100 | `MED-MIME-0100` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write fails [MED-MIME-0100] | Major | Untested |
| 101 | `MED-MIME-0101` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / fresh ticket IDs [MED-MIME-0101] | Major | Untested |
| 102 | `MED-MIME-0102` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / duplicate filename [MED-MIME-0102] | Major | Untested |
| 103 | `MED-MIME-0103` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider available [MED-MIME-0103] | Major | Untested |
| 104 | `MED-MIME-0104` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider absent [MED-MIME-0104] | Major | Untested |
| 105 | `MED-MIME-0105` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write available [MED-MIME-0105] | Major | Untested |
| 106 | `MED-MIME-0106` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write fails [MED-MIME-0106] | Major | Untested |
| 107 | `MED-MIME-0107` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / fresh ticket IDs [MED-MIME-0107] | Major | Untested |
| 108 | `MED-MIME-0108` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / duplicate filename [MED-MIME-0108] | Major | Untested |
| 109 | `MED-MIME-0109` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0109] | Major | Untested |
| 110 | `MED-MIME-0110` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0110] | Major | Untested |
| 111 | `MED-MIME-0111` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0111] | Major | Untested |
| 112 | `MED-MIME-0112` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0112] | Major | Untested |
| 113 | `MED-MIME-0113` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0113] | Major | Untested |
| 114 | `MED-MIME-0114` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0114] | Major | Untested |
| 115 | `MED-MIME-0115` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider available [MED-MIME-0115] | Major | Untested |
| 116 | `MED-MIME-0116` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider absent [MED-MIME-0116] | Major | Untested |
| 117 | `MED-MIME-0117` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write available [MED-MIME-0117] | Major | Untested |
| 118 | `MED-MIME-0118` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write fails [MED-MIME-0118] | Major | Untested |
| 119 | `MED-MIME-0119` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / fresh ticket IDs [MED-MIME-0119] | Major | Untested |
| 120 | `MED-MIME-0120` | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / duplicate filename [MED-MIME-0120] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. MED-MIME-0001 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider available [MED-MIME-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0001 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider available [MED-MIME-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. MED-MIME-0002 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider absent [MED-MIME-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0002 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / provider absent [MED-MIME-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('image/jpeg') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. MED-MIME-0003 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write available [MED-MIME-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0003 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write available [MED-MIME-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. MED-MIME-0004 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write fails [MED-MIME-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0004 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / SQL write fails [MED-MIME-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. MED-MIME-0005 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / fresh ticket IDs [MED-MIME-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0005 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / fresh ticket IDs [MED-MIME-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. MED-MIME-0006 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / duplicate filename [MED-MIME-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0006 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/jpeg / duplicate filename [MED-MIME-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/jpeg / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. MED-MIME-0007 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider available [MED-MIME-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0007 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider available [MED-MIME-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. MED-MIME-0008 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider absent [MED-MIME-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0008 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / provider absent [MED-MIME-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('image/png') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. MED-MIME-0009 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write available [MED-MIME-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0009 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write available [MED-MIME-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. MED-MIME-0010 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write fails [MED-MIME-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0010 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / SQL write fails [MED-MIME-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/png') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. MED-MIME-0011 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / fresh ticket IDs [MED-MIME-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0011 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / fresh ticket IDs [MED-MIME-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. MED-MIME-0012 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / duplicate filename [MED-MIME-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0012 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/png / duplicate filename [MED-MIME-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/png / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. MED-MIME-0013 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider available [MED-MIME-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0013 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider available [MED-MIME-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. MED-MIME-0014 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider absent [MED-MIME-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0014 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / provider absent [MED-MIME-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('image/webp') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. MED-MIME-0015 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write available [MED-MIME-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0015 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write available [MED-MIME-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. MED-MIME-0016 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write fails [MED-MIME-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0016 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / SQL write fails [MED-MIME-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/webp') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. MED-MIME-0017 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / fresh ticket IDs [MED-MIME-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0017 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / fresh ticket IDs [MED-MIME-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. MED-MIME-0018 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / duplicate filename [MED-MIME-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0018 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/webp / duplicate filename [MED-MIME-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/webp / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. MED-MIME-0019 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider available [MED-MIME-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0019 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider available [MED-MIME-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/gif' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. MED-MIME-0020 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider absent [MED-MIME-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0020 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / provider absent [MED-MIME-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('image/gif') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. MED-MIME-0021 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write available [MED-MIME-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0021 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write available [MED-MIME-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/gif' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. MED-MIME-0022 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write fails [MED-MIME-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0022 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / SQL write fails [MED-MIME-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/gif' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. MED-MIME-0023 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / fresh ticket IDs [MED-MIME-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0023 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / fresh ticket IDs [MED-MIME-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/gif' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. MED-MIME-0024 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / duplicate filename [MED-MIME-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0024 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/gif / duplicate filename [MED-MIME-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/gif / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/gif' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. MED-MIME-0025 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider available [MED-MIME-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0025 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider available [MED-MIME-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/svg+xml' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. MED-MIME-0026 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider absent [MED-MIME-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0026 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / provider absent [MED-MIME-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('image/svg+xml') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. MED-MIME-0027 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write available [MED-MIME-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0027 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write available [MED-MIME-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/svg+xml' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. MED-MIME-0028 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write fails [MED-MIME-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0028 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / SQL write fails [MED-MIME-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/svg+xml' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. MED-MIME-0029 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / fresh ticket IDs [MED-MIME-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0029 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / fresh ticket IDs [MED-MIME-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/svg+xml' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. MED-MIME-0030 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / duplicate filename [MED-MIME-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0030 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / image/svg+xml / duplicate filename [MED-MIME-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / image/svg+xml / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'image/svg+xml' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. MED-MIME-0031 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider available [MED-MIME-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0031 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider available [MED-MIME-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. MED-MIME-0032 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider absent [MED-MIME-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0032 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / provider absent [MED-MIME-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('video/mp4') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. MED-MIME-0033 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write available [MED-MIME-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0033 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write available [MED-MIME-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. MED-MIME-0034 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write fails [MED-MIME-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0034 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / SQL write fails [MED-MIME-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/mp4') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. MED-MIME-0035 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / fresh ticket IDs [MED-MIME-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0035 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / fresh ticket IDs [MED-MIME-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. MED-MIME-0036 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / duplicate filename [MED-MIME-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0036 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/mp4 / duplicate filename [MED-MIME-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/mp4 / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. MED-MIME-0037 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider available [MED-MIME-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0037 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider available [MED-MIME-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. MED-MIME-0038 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider absent [MED-MIME-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0038 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / provider absent [MED-MIME-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('video/webm') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. MED-MIME-0039 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write available [MED-MIME-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0039 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write available [MED-MIME-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. MED-MIME-0040 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write fails [MED-MIME-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0040 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / SQL write fails [MED-MIME-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/webm') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. MED-MIME-0041 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / fresh ticket IDs [MED-MIME-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0041 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / fresh ticket IDs [MED-MIME-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. MED-MIME-0042 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / duplicate filename [MED-MIME-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0042 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/webm / duplicate filename [MED-MIME-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/webm / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. MED-MIME-0043 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider available [MED-MIME-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0043 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider available [MED-MIME-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. MED-MIME-0044 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider absent [MED-MIME-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0044 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / provider absent [MED-MIME-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('video/quicktime') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. MED-MIME-0045 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write available [MED-MIME-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0045 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write available [MED-MIME-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. MED-MIME-0046 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write fails [MED-MIME-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0046 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / SQL write fails [MED-MIME-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. MED-MIME-0047 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / fresh ticket IDs [MED-MIME-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0047 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / fresh ticket IDs [MED-MIME-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. MED-MIME-0048 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / duplicate filename [MED-MIME-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0048 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / video/quicktime / duplicate filename [MED-MIME-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / video/quicktime / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. MED-MIME-0049 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0049 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. MED-MIME-0050 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0050 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('MIME image/jpeg gửi nhầm vào kind=video') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. MED-MIME-0051 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0051 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. MED-MIME-0052 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0052 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. MED-MIME-0053 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0053 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. MED-MIME-0054 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0054 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. MED-MIME-0055 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider available [MED-MIME-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0055 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider available [MED-MIME-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME application/pdf' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. MED-MIME-0056 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider absent [MED-MIME-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0056 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / provider absent [MED-MIME-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket ('MIME application/pdf') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. MED-MIME-0057 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write available [MED-MIME-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0057 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write available [MED-MIME-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME application/pdf' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. MED-MIME-0058 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write fails [MED-MIME-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0058 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / SQL write fails [MED-MIME-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME application/pdf' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. MED-MIME-0059 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / fresh ticket IDs [MED-MIME-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0059 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / fresh ticket IDs [MED-MIME-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME application/pdf' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. MED-MIME-0060 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / duplicate filename [MED-MIME-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0060 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Member còn hạn / MIME application/pdf / duplicate filename [MED-MIME-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Member còn hạn / MIME application/pdf / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Member còn hạn' (Bearer QA_MEMBER_ACTIVE) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn; auth: Bearer QA_MEMBER_ACTIVE. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Member còn hạn gọi POST /api/media/upload-ticket với 'MIME application/pdf' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. MED-MIME-0061 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider available [MED-MIME-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0061 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider available [MED-MIME-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. MED-MIME-0062 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider absent [MED-MIME-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0062 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / provider absent [MED-MIME-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('image/jpeg') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. MED-MIME-0063 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write available [MED-MIME-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0063 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write available [MED-MIME-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. MED-MIME-0064 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write fails [MED-MIME-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0064 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / SQL write fails [MED-MIME-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. MED-MIME-0065 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / fresh ticket IDs [MED-MIME-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0065 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / fresh ticket IDs [MED-MIME-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. MED-MIME-0066 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / duplicate filename [MED-MIME-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0066 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/jpeg / duplicate filename [MED-MIME-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/jpeg / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/jpeg': kind="image"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/jpeg', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. MED-MIME-0067 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider available [MED-MIME-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0067 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider available [MED-MIME-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. MED-MIME-0068 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider absent [MED-MIME-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0068 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / provider absent [MED-MIME-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('image/png') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. MED-MIME-0069 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write available [MED-MIME-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0069 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write available [MED-MIME-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. MED-MIME-0070 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write fails [MED-MIME-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0070 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / SQL write fails [MED-MIME-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/png') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. MED-MIME-0071 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / fresh ticket IDs [MED-MIME-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0071 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / fresh ticket IDs [MED-MIME-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. MED-MIME-0072 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / duplicate filename [MED-MIME-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0072 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/png / duplicate filename [MED-MIME-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/png / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/png': kind="image"; contentType="image/png"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/png"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/png', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. MED-MIME-0073 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider available [MED-MIME-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0073 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider available [MED-MIME-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. MED-MIME-0074 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider absent [MED-MIME-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0074 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / provider absent [MED-MIME-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('image/webp') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. MED-MIME-0075 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write available [MED-MIME-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0075 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write available [MED-MIME-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. MED-MIME-0076 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write fails [MED-MIME-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0076 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / SQL write fails [MED-MIME-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/webp') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. MED-MIME-0077 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / fresh ticket IDs [MED-MIME-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0077 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / fresh ticket IDs [MED-MIME-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. MED-MIME-0078 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / duplicate filename [MED-MIME-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0078 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/webp / duplicate filename [MED-MIME-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/webp / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/webp': kind="image"; contentType="image/webp"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/webp"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('image/webp', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. MED-MIME-0079 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider available [MED-MIME-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0079 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider available [MED-MIME-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/gif' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. MED-MIME-0080 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider absent [MED-MIME-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0080 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / provider absent [MED-MIME-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('image/gif') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 81. MED-MIME-0081 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write available [MED-MIME-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0081 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write available [MED-MIME-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/gif' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 82. MED-MIME-0082 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write fails [MED-MIME-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0082 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / SQL write fails [MED-MIME-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/gif' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 83. MED-MIME-0083 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / fresh ticket IDs [MED-MIME-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0083 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / fresh ticket IDs [MED-MIME-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/gif' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 84. MED-MIME-0084 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / duplicate filename [MED-MIME-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0084 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/gif / duplicate filename [MED-MIME-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/gif / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/gif': kind="image"; contentType="image/gif"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/gif"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/gif' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 85. MED-MIME-0085 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider available [MED-MIME-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0085 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider available [MED-MIME-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/svg+xml' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 86. MED-MIME-0086 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider absent [MED-MIME-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0086 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / provider absent [MED-MIME-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('image/svg+xml') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 87. MED-MIME-0087 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write available [MED-MIME-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0087 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write available [MED-MIME-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/svg+xml' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 88. MED-MIME-0088 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write fails [MED-MIME-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0088 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / SQL write fails [MED-MIME-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/svg+xml' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 89. MED-MIME-0089 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / fresh ticket IDs [MED-MIME-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0089 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / fresh ticket IDs [MED-MIME-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/svg+xml' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 90. MED-MIME-0090 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / duplicate filename [MED-MIME-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0090 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / image/svg+xml / duplicate filename [MED-MIME-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / image/svg+xml / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'image/svg+xml': kind="image"; contentType="image/svg+xml"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="image/svg+xml"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'image/svg+xml' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 91. MED-MIME-0091 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider available [MED-MIME-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0091 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider available [MED-MIME-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 92. MED-MIME-0092 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider absent [MED-MIME-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0092 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / provider absent [MED-MIME-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('video/mp4') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 93. MED-MIME-0093 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write available [MED-MIME-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0093 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write available [MED-MIME-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 94. MED-MIME-0094 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write fails [MED-MIME-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0094 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / SQL write fails [MED-MIME-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/mp4') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 95. MED-MIME-0095 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / fresh ticket IDs [MED-MIME-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0095 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / fresh ticket IDs [MED-MIME-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 96. MED-MIME-0096 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / duplicate filename [MED-MIME-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0096 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/mp4 / duplicate filename [MED-MIME-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/mp4 / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/mp4': kind="video"; contentType="video/mp4"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/mp4"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/mp4', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 97. MED-MIME-0097 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider available [MED-MIME-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0097 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider available [MED-MIME-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 98. MED-MIME-0098 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider absent [MED-MIME-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0098 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / provider absent [MED-MIME-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('video/webm') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 99. MED-MIME-0099 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write available [MED-MIME-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0099 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write available [MED-MIME-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 100. MED-MIME-0100 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write fails [MED-MIME-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0100 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / SQL write fails [MED-MIME-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/webm') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 101. MED-MIME-0101 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / fresh ticket IDs [MED-MIME-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0101 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / fresh ticket IDs [MED-MIME-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 102. MED-MIME-0102 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / duplicate filename [MED-MIME-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0102 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/webm / duplicate filename [MED-MIME-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/webm / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/webm': kind="video"; contentType="video/webm"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/webm"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/webm', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 103. MED-MIME-0103 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider available [MED-MIME-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0103 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider available [MED-MIME-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'provider available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ trả 200 kèm chữ ký đúng resourceType; MIME sai trả 400). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 104. MED-MIME-0104 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider absent [MED-MIME-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0104 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / provider absent [MED-MIME-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('video/quicktime') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 105. MED-MIME-0105 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write available [MED-MIME-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0105 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write available [MED-MIME-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'SQL write available'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ ghi đúng 1 dòng UploadTickets kèm ExpectedBytes & ExpiresAtUtc (+15 phút)). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 106. MED-MIME-0106 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write fails [MED-MIME-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0106 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / SQL write fails [MED-MIME-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime') nhưng gặp lỗi ghi SQL (SQL write fails): SaveChangesAsync ném lỗi, trả HTTP 500 JSON an toàn không lộ Cloudinary ApiSecret và không lưu ticket hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 107. MED-MIME-0107 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / fresh ticket IDs [MED-MIME-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0107 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / fresh ticket IDs [MED-MIME-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'fresh ticket IDs'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ luôn sinh TicketId GUID mới và dọn ticket rác quá hạn > 24h). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 108. MED-MIME-0108 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / duplicate filename [MED-MIME-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0108 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / video/quicktime / duplicate filename [MED-MIME-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / video/quicktime / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'video/quicktime': kind="video"; contentType="video/quicktime"; size=1048576. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="video/quicktime"; size=1048576. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket hợp lệ ('video/quicktime', 'duplicate filename'): trả HTTP 200 OK kèm ticketId mới, uploadUrl, fields ký sẵn (không lộ ApiSecret), ExpiresAtUtc=+15 phút và lưu 1 dòng UploadTickets (MIME hợp lệ vẫn được cấp public_id riêng biệt, không ghi đè tài nguyên cũ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 109. MED-MIME-0109 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0109 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider available [MED-MIME-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 110. MED-MIME-0110 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0110 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / provider absent [MED-MIME-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('MIME image/jpeg gửi nhầm vào kind=video') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 111. MED-MIME-0111 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0111 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write available [MED-MIME-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 112. MED-MIME-0112 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0112 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails [MED-MIME-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 113. MED-MIME-0113 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0113 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs [MED-MIME-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 114. MED-MIME-0114 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0114 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename [MED-MIME-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME image/jpeg gửi nhầm vào kind=video / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME image/jpeg gửi nhầm vào kind=video': kind="video"; contentType="image/jpeg"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="video"; contentType="image/jpeg"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME image/jpeg gửi nhầm vào kind=video' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 115. MED-MIME-0115 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider available [MED-MIME-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0115 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider available [MED-MIME-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / provider available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials đã cấu hình; SQL sẵn sàng. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary credentials đã cấu hình; SQL sẵn sàng. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME application/pdf' (provider available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 116. MED-MIME-0116 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider absent [MED-MIME-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0116 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / provider absent [MED-MIME-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / provider absent. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary credentials bị bỏ trống (!IsConfigured). 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'provider absent'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary credentials bị bỏ trống (!IsConfigured). Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket ('MIME application/pdf') khi Cloudinary chưa cấu hình (provider absent): MediaController kiểm tra !cloudinary.IsConfigured và trả ngay HTTP 503 Service Unavailable; 0 dòng UploadTickets được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 117. MED-MIME-0117 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write available [MED-MIME-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0117 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write available [MED-MIME-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / SQL write available. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write available'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; kết nối MediaDbContext ổn định. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME application/pdf' (SQL write available): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 118. MED-MIME-0118 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write fails [MED-MIME-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0118 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / SQL write fails [MED-MIME-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / SQL write fails. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'SQL write fails'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary sẵn sàng; giả lập SaveChangesAsync ném DbUpdateException. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME application/pdf' (SQL write fails): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 119. MED-MIME-0119 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / fresh ticket IDs [MED-MIME-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0119 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / fresh ticket IDs [MED-MIME-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / fresh ticket IDs. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'fresh ticket IDs'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; gọi 2 lần độc lập. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME application/pdf' (fresh ticket IDs): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 120. MED-MIME-0120 — Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / duplicate filename [MED-MIME-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | MED-MIME-0120 |
| 3 | **Tên kiểm thử** | Ma trận MIME type image/video được phép và bị từ chối [POST /api/media/upload-ticket] — Admin / MIME application/pdf / duplicate filename [MED-MIME-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Ma trận MIME type image/video được phép và bị từ chối tại POST /api/media/upload-ticket với Admin / MIME application/pdf / duplicate filename. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập; Gateway/service theo endpoint trong case; SQL database riêng; Redis/RabbitMQ test instance khi case cần; fixed UTC clock cho boundary; không dùng provider/credential production. |
| 6 | **Các bước thực hiện** | 1) Reset isolated DB/dependencies; seed fixture: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. 2) Thiết lập xác thực cho 'Admin' (Bearer QA_ADMIN) và ghi snapshot DB/outbox/cache trước request. 3) Gửi POST /api/media/upload-ticket với vector 'MIME application/pdf': kind="image"; contentType="application/pdf"; size=2048. 4) Đối chiếu HTTP status/body và kiểm tra hậu kiểm DB/Outbox/Cache cho kịch bản 'duplicate filename'. 5) Lưu evidence đã che token, password, PAN/CVV và service key. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin; auth: Bearer QA_ADMIN. Request: kind="image"; contentType="application/pdf"; size=2048. Fixture/precondition: Cloudinary & SQL sẵn sàng; trùng fileName với ticket trước đó. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Admin gọi POST /api/media/upload-ticket với 'MIME application/pdf' (duplicate filename): IsSupportedContentType trả false -> trả HTTP 400 Bad Request ('This media type is not supported.'); không tạo UploadTicket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Services/CloudinaryUploadProvider.cs; MediaController.CreateUploadTicket. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
