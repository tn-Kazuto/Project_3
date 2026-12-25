# CAT-LOOKUP — Danh mục/lookup

- **Service / Thư mục:** `04-catalog` — Catalog - Recipe - Tip
- **Mã nguồn đối chiếu:** `services/catalog/`
- **Tổng số test case:** **80** (`Critical`: 0 · `Major`: 80 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `CAT-LOOKUP-0001` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=empty categories [CAT-LOOKUP-0001] | Major | Untested |
| 2 | `CAT-LOOKUP-0002` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=empty categories [CAT-LOOKUP-0002] | Major | Untested |
| 3 | `CAT-LOOKUP-0003` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=list collection; fixture=one category [CAT-LOOKUP-0003] | Major | Untested |
| 4 | `CAT-LOOKUP-0004` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=detail by ID; fixture=one category [CAT-LOOKUP-0004] | Major | Untested |
| 5 | `CAT-LOOKUP-0005` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=many names unsorted [CAT-LOOKUP-0005] | Major | Untested |
| 6 | `CAT-LOOKUP-0006` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=many names unsorted [CAT-LOOKUP-0006] | Major | Untested |
| 7 | `CAT-LOOKUP-0007` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=names differing only by case [CAT-LOOKUP-0007] | Major | Untested |
| 8 | `CAT-LOOKUP-0008` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=names differing only by case [CAT-LOOKUP-0008] | Major | Untested |
| 9 | `CAT-LOOKUP-0009` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Unicode category names [CAT-LOOKUP-0009] | Major | Untested |
| 10 | `CAT-LOOKUP-0010` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Unicode category names [CAT-LOOKUP-0010] | Major | Untested |
| 11 | `CAT-LOOKUP-0011` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=description null/empty/500 chars [CAT-LOOKUP-0011] | Major | Untested |
| 12 | `CAT-LOOKUP-0012` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=description null/empty/500 chars [CAT-LOOKUP-0012] | Major | Untested |
| 13 | `CAT-LOOKUP-0013` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with free recipes only [CAT-LOOKUP-0013] | Major | Untested |
| 14 | `CAT-LOOKUP-0014` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with free recipes only [CAT-LOOKUP-0014] | Major | Untested |
| 15 | `CAT-LOOKUP-0015` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with paid recipes only [CAT-LOOKUP-0015] | Major | Untested |
| 16 | `CAT-LOOKUP-0016` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with paid recipes only [CAT-LOOKUP-0016] | Major | Untested |
| 17 | `CAT-LOOKUP-0017` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0017] | Major | Untested |
| 18 | `CAT-LOOKUP-0018` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0018] | Major | Untested |
| 19 | `CAT-LOOKUP-0019` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with no recipes [CAT-LOOKUP-0019] | Major | Untested |
| 20 | `CAT-LOOKUP-0020` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with no recipes [CAT-LOOKUP-0020] | Major | Untested |
| 21 | `CAT-LOOKUP-0021` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with one recipe [CAT-LOOKUP-0021] | Major | Untested |
| 22 | `CAT-LOOKUP-0022` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with one recipe [CAT-LOOKUP-0022] | Major | Untested |
| 23 | `CAT-LOOKUP-0023` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with 100 recipes [CAT-LOOKUP-0023] | Major | Untested |
| 24 | `CAT-LOOKUP-0024` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with 100 recipes [CAT-LOOKUP-0024] | Major | Untested |
| 25 | `CAT-LOOKUP-0025` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0025] | Major | Untested |
| 26 | `CAT-LOOKUP-0026` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0026] | Major | Untested |
| 27 | `CAT-LOOKUP-0027` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID first alphabetically [CAT-LOOKUP-0027] | Major | Untested |
| 28 | `CAT-LOOKUP-0028` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID first alphabetically [CAT-LOOKUP-0028] | Major | Untested |
| 29 | `CAT-LOOKUP-0029` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID last alphabetically [CAT-LOOKUP-0029] | Major | Untested |
| 30 | `CAT-LOOKUP-0030` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID last alphabetically [CAT-LOOKUP-0030] | Major | Untested |
| 31 | `CAT-LOOKUP-0031` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0031] | Major | Untested |
| 32 | `CAT-LOOKUP-0032` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0032] | Major | Untested |
| 33 | `CAT-LOOKUP-0033` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0033] | Major | Untested |
| 34 | `CAT-LOOKUP-0034` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0034] | Major | Untested |
| 35 | `CAT-LOOKUP-0035` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0035] | Major | Untested |
| 36 | `CAT-LOOKUP-0036` | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0036] | Major | Untested |
| 37 | `CAT-LOOKUP-0037` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0037] | Major | Untested |
| 38 | `CAT-LOOKUP-0038` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0038] | Major | Untested |
| 39 | `CAT-LOOKUP-0039` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=cached category list after 300 seconds [CAT-LOOKUP-0039] | Major | Untested |
| 40 | `CAT-LOOKUP-0040` | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=cached category list after 300 seconds [CAT-LOOKUP-0040] | Major | Untested |
| 41 | `CAT-LOOKUP-0041` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=list collection; fixture=empty FAQ table [CAT-LOOKUP-0041] | Major | Untested |
| 42 | `CAT-LOOKUP-0042` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=detail by ID; fixture=empty FAQ table [CAT-LOOKUP-0042] | Major | Untested |
| 43 | `CAT-LOOKUP-0043` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=list collection; fixture=one FAQ [CAT-LOOKUP-0043] | Major | Untested |
| 44 | `CAT-LOOKUP-0044` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=detail by ID; fixture=one FAQ [CAT-LOOKUP-0044] | Major | Untested |
| 45 | `CAT-LOOKUP-0045` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=seven seeded FAQ rows [CAT-LOOKUP-0045] | Major | Untested |
| 46 | `CAT-LOOKUP-0046` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=seven seeded FAQ rows [CAT-LOOKUP-0046] | Major | Untested |
| 47 | `CAT-LOOKUP-0047` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=unsorted DisplayOrder [CAT-LOOKUP-0047] | Major | Untested |
| 48 | `CAT-LOOKUP-0048` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=unsorted DisplayOrder [CAT-LOOKUP-0048] | Major | Untested |
| 49 | `CAT-LOOKUP-0049` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0049] | Major | Untested |
| 50 | `CAT-LOOKUP-0050` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0050] | Major | Untested |
| 51 | `CAT-LOOKUP-0051` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Unicode question and answer [CAT-LOOKUP-0051] | Major | Untested |
| 52 | `CAT-LOOKUP-0052` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Unicode question and answer [CAT-LOOKUP-0052] | Major | Untested |
| 53 | `CAT-LOOKUP-0053` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=500-char question [CAT-LOOKUP-0053] | Major | Untested |
| 54 | `CAT-LOOKUP-0054` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=500-char question [CAT-LOOKUP-0054] | Major | Untested |
| 55 | `CAT-LOOKUP-0055` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=long nvarchar(max) answer [CAT-LOOKUP-0055] | Major | Untested |
| 56 | `CAT-LOOKUP-0056` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=long nvarchar(max) answer [CAT-LOOKUP-0056] | Major | Untested |
| 57 | `CAT-LOOKUP-0057` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=same question different IDs [CAT-LOOKUP-0057] | Major | Untested |
| 58 | `CAT-LOOKUP-0058` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=same question different IDs [CAT-LOOKUP-0058] | Major | Untested |
| 59 | `CAT-LOOKUP-0059` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing first ID [CAT-LOOKUP-0059] | Major | Untested |
| 60 | `CAT-LOOKUP-0060` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing first ID [CAT-LOOKUP-0060] | Major | Untested |
| 61 | `CAT-LOOKUP-0061` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing last ID [CAT-LOOKUP-0061] | Major | Untested |
| 62 | `CAT-LOOKUP-0062` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing last ID [CAT-LOOKUP-0062] | Major | Untested |
| 63 | `CAT-LOOKUP-0063` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0063] | Major | Untested |
| 64 | `CAT-LOOKUP-0064` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0064] | Major | Untested |
| 65 | `CAT-LOOKUP-0065` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0065] | Major | Untested |
| 66 | `CAT-LOOKUP-0066` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0066] | Major | Untested |
| 67 | `CAT-LOOKUP-0067` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0067] | Major | Untested |
| 68 | `CAT-LOOKUP-0068` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0068] | Major | Untested |
| 69 | `CAT-LOOKUP-0069` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0069] | Major | Untested |
| 70 | `CAT-LOOKUP-0070` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0070] | Major | Untested |
| 71 | `CAT-LOOKUP-0071` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0071] | Major | Untested |
| 72 | `CAT-LOOKUP-0072` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0072] | Major | Untested |
| 73 | `CAT-LOOKUP-0073` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache hit [CAT-LOOKUP-0073] | Major | Untested |
| 74 | `CAT-LOOKUP-0074` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache hit [CAT-LOOKUP-0074] | Major | Untested |
| 75 | `CAT-LOOKUP-0075` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0075] | Major | Untested |
| 76 | `CAT-LOOKUP-0076` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0076] | Major | Untested |
| 77 | `CAT-LOOKUP-0077` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0077] | Major | Untested |
| 78 | `CAT-LOOKUP-0078` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0078] | Major | Untested |
| 79 | `CAT-LOOKUP-0079` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0079] | Major | Untested |
| 80 | `CAT-LOOKUP-0080` | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0080] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. CAT-LOOKUP-0001 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=empty categories [CAT-LOOKUP-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0001 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=empty categories [CAT-LOOKUP-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=empty categories'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=empty categories; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=empty categories]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=empty categories; Redis category cache state isolated; case input: operation=list collection; fixture=empty categories; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=empty categories] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. CAT-LOOKUP-0002 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=empty categories [CAT-LOOKUP-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0002 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=empty categories [CAT-LOOKUP-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=empty categories'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=empty categories; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=empty categories]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=empty categories; Redis category cache state isolated; case input: operation=detail by ID; fixture=empty categories; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=empty categories] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. CAT-LOOKUP-0003 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=list collection; fixture=one category [CAT-LOOKUP-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0003 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=list collection; fixture=one category [CAT-LOOKUP-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=one category'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=one category; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=one category · Redis category cache state isolated — operation=list collection; fixture=one category]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=one category · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=one category; Redis category cache state isolated; case input: operation=list collection; fixture=one category; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: SQL category/recipe fixture=one category · Redis category cache state isolated — operation=list collection; fixture=one category] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. CAT-LOOKUP-0004 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=detail by ID; fixture=one category [CAT-LOOKUP-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0004 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=one category · Redis category cache state isolated] — operation=detail by ID; fixture=one category [CAT-LOOKUP-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=one category'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=one category; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=one category · Redis category cache state isolated — operation=detail by ID; fixture=one category]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=one category · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=one category; Redis category cache state isolated; case input: operation=detail by ID; fixture=one category; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: SQL category/recipe fixture=one category · Redis category cache state isolated — operation=detail by ID; fixture=one category] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. CAT-LOOKUP-0005 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=many names unsorted [CAT-LOOKUP-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0005 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=many names unsorted [CAT-LOOKUP-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=many names unsorted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=many names unsorted; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=many names unsorted]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=many names unsorted; Redis category cache state isolated; case input: operation=list collection; fixture=many names unsorted; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=many names unsorted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. CAT-LOOKUP-0006 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=many names unsorted [CAT-LOOKUP-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0006 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=many names unsorted [CAT-LOOKUP-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=many names unsorted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=many names unsorted; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=many names unsorted]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=many names unsorted; Redis category cache state isolated; case input: operation=detail by ID; fixture=many names unsorted; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=many names unsorted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. CAT-LOOKUP-0007 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=names differing only by case [CAT-LOOKUP-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0007 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=names differing only by case [CAT-LOOKUP-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=names differing only by case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=names differing only by case; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=names differing only by case]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=names differing only by case; Redis category cache state isolated; case input: operation=list collection; fixture=names differing only by case; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=names differing only by case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. CAT-LOOKUP-0008 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=names differing only by case [CAT-LOOKUP-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0008 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=names differing only by case [CAT-LOOKUP-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=names differing only by case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=names differing only by case; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=names differing only by case]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=names differing only by case; Redis category cache state isolated; case input: operation=detail by ID; fixture=names differing only by case; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=names differing only by case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. CAT-LOOKUP-0009 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Unicode category names [CAT-LOOKUP-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0009 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Unicode category names [CAT-LOOKUP-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=Unicode category names'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=Unicode category names; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=Unicode category names]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=Unicode category names; Redis category cache state isolated; case input: operation=list collection; fixture=Unicode category names; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=Unicode category names] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. CAT-LOOKUP-0010 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Unicode category names [CAT-LOOKUP-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0010 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Unicode category names [CAT-LOOKUP-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=Unicode category names'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=Unicode category names; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=Unicode category names]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=Unicode category names; Redis category cache state isolated; case input: operation=detail by ID; fixture=Unicode category names; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=Unicode category names] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. CAT-LOOKUP-0011 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=description null/empty/500 chars [CAT-LOOKUP-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0011 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=description null/empty/500 chars [CAT-LOOKUP-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=description null/empty/500 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=description null/empty/500 chars; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=description null/empty/500 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=description null/empty/500 chars; Redis category cache state isolated; case input: operation=list collection; fixture=description null/empty/500 chars; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=description null/empty/500 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. CAT-LOOKUP-0012 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=description null/empty/500 chars [CAT-LOOKUP-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0012 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=description null/empty/500 chars [CAT-LOOKUP-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=description null/empty/500 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=description null/empty/500 chars; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=description null/empty/500 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=description null/empty/500 chars; Redis category cache state isolated; case input: operation=detail by ID; fixture=description null/empty/500 chars; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=description null/empty/500 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. CAT-LOOKUP-0013 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with free recipes only [CAT-LOOKUP-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0013 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with free recipes only [CAT-LOOKUP-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with free recipes only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with free recipes only; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with free recipes only]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with free recipes only; Redis category cache state isolated; case input: operation=list collection; fixture=category with free recipes only; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with free recipes only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. CAT-LOOKUP-0014 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with free recipes only [CAT-LOOKUP-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0014 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with free recipes only [CAT-LOOKUP-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with free recipes only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with free recipes only; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with free recipes only]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with free recipes only; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with free recipes only; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with free recipes only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. CAT-LOOKUP-0015 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with paid recipes only [CAT-LOOKUP-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0015 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with paid recipes only [CAT-LOOKUP-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with paid recipes only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with paid recipes only; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with paid recipes only]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with paid recipes only; Redis category cache state isolated; case input: operation=list collection; fixture=category with paid recipes only; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with paid recipes only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. CAT-LOOKUP-0016 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with paid recipes only [CAT-LOOKUP-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0016 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with paid recipes only [CAT-LOOKUP-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with paid recipes only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with paid recipes only; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with paid recipes only]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with paid recipes only; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with paid recipes only; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with paid recipes only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. CAT-LOOKUP-0017 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0017 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with mixed free/paid recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with mixed free/paid recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with mixed free/paid recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with mixed free/paid recipes; Redis category cache state isolated; case input: operation=list collection; fixture=category with mixed free/paid recipes; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with mixed free/paid recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. CAT-LOOKUP-0018 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0018 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with mixed free/paid recipes [CAT-LOOKUP-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with mixed free/paid recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with mixed free/paid recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with mixed free/paid recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with mixed free/paid recipes; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with mixed free/paid recipes; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with mixed free/paid recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. CAT-LOOKUP-0019 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with no recipes [CAT-LOOKUP-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0019 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with no recipes [CAT-LOOKUP-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with no recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with no recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with no recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with no recipes; Redis category cache state isolated; case input: operation=list collection; fixture=category with no recipes; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with no recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. CAT-LOOKUP-0020 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with no recipes [CAT-LOOKUP-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0020 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with no recipes [CAT-LOOKUP-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with no recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with no recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with no recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with no recipes; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with no recipes; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with no recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. CAT-LOOKUP-0021 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with one recipe [CAT-LOOKUP-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0021 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with one recipe [CAT-LOOKUP-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with one recipe'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with one recipe; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with one recipe]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with one recipe; Redis category cache state isolated; case input: operation=list collection; fixture=category with one recipe; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with one recipe] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. CAT-LOOKUP-0022 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with one recipe [CAT-LOOKUP-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0022 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with one recipe [CAT-LOOKUP-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with one recipe'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with one recipe; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with one recipe]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with one recipe; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with one recipe; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with one recipe] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. CAT-LOOKUP-0023 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with 100 recipes [CAT-LOOKUP-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0023 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=category with 100 recipes [CAT-LOOKUP-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=category with 100 recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with 100 recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=category with 100 recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with 100 recipes; Redis category cache state isolated; case input: operation=list collection; fixture=category with 100 recipes; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=category with 100 recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. CAT-LOOKUP-0024 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with 100 recipes [CAT-LOOKUP-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0024 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=category with 100 recipes [CAT-LOOKUP-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=category with 100 recipes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=category with 100 recipes; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with 100 recipes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=category with 100 recipes; Redis category cache state isolated; case input: operation=detail by ID; fixture=category with 100 recipes; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=category with 100 recipes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. CAT-LOOKUP-0025 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0025 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=RecipeCount includes all visibility levels'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=RecipeCount includes all visibility levels; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=RecipeCount includes all visibility levels]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=RecipeCount includes all visibility levels; Redis category cache state isolated; case input: operation=list collection; fixture=RecipeCount includes all visibility levels; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=RecipeCount includes all visibility levels] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. CAT-LOOKUP-0026 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0026 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=RecipeCount includes all visibility levels [CAT-LOOKUP-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=RecipeCount includes all visibility levels'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=RecipeCount includes all visibility levels; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=RecipeCount includes all visibility levels]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=RecipeCount includes all visibility levels; Redis category cache state isolated; case input: operation=detail by ID; fixture=RecipeCount includes all visibility levels; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=RecipeCount includes all visibility levels] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. CAT-LOOKUP-0027 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID first alphabetically [CAT-LOOKUP-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0027 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID first alphabetically [CAT-LOOKUP-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=existing ID first alphabetically'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=existing ID first alphabetically; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=existing ID first alphabetically]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=existing ID first alphabetically; Redis category cache state isolated; case input: operation=list collection; fixture=existing ID first alphabetically; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=existing ID first alphabetically] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. CAT-LOOKUP-0028 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID first alphabetically [CAT-LOOKUP-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0028 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID first alphabetically [CAT-LOOKUP-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=existing ID first alphabetically'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=existing ID first alphabetically; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=existing ID first alphabetically]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=existing ID first alphabetically; Redis category cache state isolated; case input: operation=detail by ID; fixture=existing ID first alphabetically; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=existing ID first alphabetically] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. CAT-LOOKUP-0029 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID last alphabetically [CAT-LOOKUP-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0029 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=existing ID last alphabetically [CAT-LOOKUP-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=existing ID last alphabetically'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=existing ID last alphabetically; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=existing ID last alphabetically]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=existing ID last alphabetically; Redis category cache state isolated; case input: operation=list collection; fixture=existing ID last alphabetically; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=existing ID last alphabetically] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. CAT-LOOKUP-0030 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID last alphabetically [CAT-LOOKUP-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0030 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=existing ID last alphabetically [CAT-LOOKUP-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=existing ID last alphabetically'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=existing ID last alphabetically; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=existing ID last alphabetically]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=existing ID last alphabetically; Redis category cache state isolated; case input: operation=detail by ID; fixture=existing ID last alphabetically; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=existing ID last alphabetically] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. CAT-LOOKUP-0031 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0031 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=missing positive ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=missing positive ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=missing positive ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=missing positive ID; Redis category cache state isolated; case input: operation=list collection; fixture=missing positive ID; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=missing positive ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. CAT-LOOKUP-0032 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0032 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=missing positive ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=missing positive ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=missing positive ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=missing positive ID; Redis category cache state isolated; case input: operation=detail by ID; fixture=missing positive ID; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 Category not found; no data leakage or index error [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=missing positive ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. CAT-LOOKUP-0033 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0033 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=ID zero'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=ID zero; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=ID zero · Redis category cache state isolated — operation=list collection; fixture=ID zero]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=ID zero · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=ID zero; Redis category cache state isolated; case input: operation=list collection; fixture=ID zero; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: SQL category/recipe fixture=ID zero · Redis category cache state isolated — operation=list collection; fixture=ID zero] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. CAT-LOOKUP-0034 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0034 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=ID zero · Redis category cache state isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=ID zero'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=ID zero; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=ID zero · Redis category cache state isolated — operation=detail by ID; fixture=ID zero]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=ID zero · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=ID zero; Redis category cache state isolated; case input: operation=detail by ID; fixture=ID zero; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 Category not found; no data leakage or index error [Đối chiếu cho biến thể: SQL category/recipe fixture=ID zero · Redis category cache state isolated — operation=detail by ID; fixture=ID zero] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. CAT-LOOKUP-0035 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0035 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=negative ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=negative ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=negative ID · Redis category cache state isolated — operation=list collection; fixture=negative ID]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=negative ID · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=negative ID; Redis category cache state isolated; case input: operation=list collection; fixture=negative ID; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: SQL category/recipe fixture=negative ID · Redis category cache state isolated — operation=list collection; fixture=negative ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. CAT-LOOKUP-0036 — Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0036 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [SQL category/recipe fixture=negative ID · Redis category cache state isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=negative ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=negative ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL category/recipe fixture=negative ID · Redis category cache state isolated — operation=detail by ID; fixture=negative ID]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL category/recipe fixture=negative ID · Redis category cache state isolated] Fixture/data state: SQL category/recipe fixture=negative ID; Redis category cache state isolated; case input: operation=detail by ID; fixture=negative ID; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 Category not found; no data leakage or index error [Đối chiếu cho biến thể: SQL category/recipe fixture=negative ID · Redis category cache state isolated — operation=detail by ID; fixture=negative ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. CAT-LOOKUP-0037 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0037 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=Int32 maximum missing ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=Int32 maximum missing ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=Int32 maximum missing ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=Int32 maximum missing ID; Redis category cache state isolated; case input: operation=list collection; fixture=Int32 maximum missing ID; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=Int32 maximum missing ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. CAT-LOOKUP-0038 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0038 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=Int32 maximum missing ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=Int32 maximum missing ID; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=Int32 maximum missing ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=Int32 maximum missing ID; Redis category cache state isolated; case input: operation=detail by ID; fixture=Int32 maximum missing ID; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 Category not found; no data leakage or index error [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=Int32 maximum missing ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. CAT-LOOKUP-0039 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=cached category list after 300 seconds [CAT-LOOKUP-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0039 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=list collection; fixture=cached category list after 300 seconds [CAT-LOOKUP-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=cached category list after 300 seconds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=cached category list after 300 seconds; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=list collection; fixture=cached category list after 300 seconds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=cached category list after 300 seconds; Redis category cache state isolated; case input: operation=list collection; fixture=cached category list after 300 seconds; exact request/event/action: GET /api/categories; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; categories sorted CategoryName ascending; RecipeCount equals all recipes in category including Free and Paid [Đối chiếu cho biến thể: Redis category cache state isolated — operation=list collection; fixture=cached category list after 300 seconds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. CAT-LOOKUP-0040 — Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=cached category list after 300 seconds [CAT-LOOKUP-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0040 |
| 3 | **Tên kiểm thử** | Tra cứu danh mục ẩm thực (`/api/categories`) [Redis category cache state isolated] — operation=detail by ID; fixture=cached category list after 300 seconds [CAT-LOOKUP-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Category lookup' khi 'Category fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=cached category list after 300 seconds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL category/recipe fixture=cached category list after 300 seconds; Redis category cache state isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/categories/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis category cache state isolated — operation=detail by ID; fixture=cached category list after 300 seconds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL category/recipe fixture=cached category list after 300 seconds; Redis category cache state isolated; case input: operation=detail by ID; fixture=cached category list after 300 seconds; exact request/event/action: GET /api/categories/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail matches ID from complete CategoryDto list cache/query; Description and RecipeCount are accurate [Đối chiếu cho biến thể: Redis category cache state isolated — operation=detail by ID; fixture=cached category list after 300 seconds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: CategoriesController.GetAll/GetById; CatalogLookupService.GetCategoriesAsync/GetCategoryAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. CAT-LOOKUP-0041 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=list collection; fixture=empty FAQ table [CAT-LOOKUP-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0041 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=list collection; fixture=empty FAQ table [CAT-LOOKUP-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=empty FAQ table'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=empty FAQ table; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated — operation=list collection; fixture=empty FAQ table]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=empty FAQ table; Redis FAQ cache isolated; case input: operation=list collection; fixture=empty FAQ table; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated — operation=list collection; fixture=empty FAQ table] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. CAT-LOOKUP-0042 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=detail by ID; fixture=empty FAQ table [CAT-LOOKUP-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0042 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] — operation=detail by ID; fixture=empty FAQ table [CAT-LOOKUP-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=empty FAQ table'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=empty FAQ table; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated — operation=detail by ID; fixture=empty FAQ table]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=empty FAQ table; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=empty FAQ table; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: SQL FAQ fixture=empty FAQ table · Redis FAQ cache isolated — operation=detail by ID; fixture=empty FAQ table] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. CAT-LOOKUP-0043 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=list collection; fixture=one FAQ [CAT-LOOKUP-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0043 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=list collection; fixture=one FAQ [CAT-LOOKUP-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=one FAQ'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=one FAQ; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated — operation=list collection; fixture=one FAQ]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=one FAQ; Redis FAQ cache isolated; case input: operation=list collection; fixture=one FAQ; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated — operation=list collection; fixture=one FAQ] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. CAT-LOOKUP-0044 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=detail by ID; fixture=one FAQ [CAT-LOOKUP-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0044 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] — operation=detail by ID; fixture=one FAQ [CAT-LOOKUP-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=one FAQ'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=one FAQ; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated — operation=detail by ID; fixture=one FAQ]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=one FAQ; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=one FAQ; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: SQL FAQ fixture=one FAQ · Redis FAQ cache isolated — operation=detail by ID; fixture=one FAQ] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. CAT-LOOKUP-0045 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=seven seeded FAQ rows [CAT-LOOKUP-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0045 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=seven seeded FAQ rows [CAT-LOOKUP-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=seven seeded FAQ rows'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=seven seeded FAQ rows; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=seven seeded FAQ rows]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=seven seeded FAQ rows; Redis FAQ cache isolated; case input: operation=list collection; fixture=seven seeded FAQ rows; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=seven seeded FAQ rows] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. CAT-LOOKUP-0046 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=seven seeded FAQ rows [CAT-LOOKUP-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0046 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=seven seeded FAQ rows [CAT-LOOKUP-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=seven seeded FAQ rows'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=seven seeded FAQ rows; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=seven seeded FAQ rows]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=seven seeded FAQ rows; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=seven seeded FAQ rows; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=seven seeded FAQ rows] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. CAT-LOOKUP-0047 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=unsorted DisplayOrder [CAT-LOOKUP-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0047 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=unsorted DisplayOrder [CAT-LOOKUP-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=unsorted DisplayOrder'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=unsorted DisplayOrder; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=unsorted DisplayOrder]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=unsorted DisplayOrder; Redis FAQ cache isolated; case input: operation=list collection; fixture=unsorted DisplayOrder; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=unsorted DisplayOrder] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. CAT-LOOKUP-0048 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=unsorted DisplayOrder [CAT-LOOKUP-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0048 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=unsorted DisplayOrder [CAT-LOOKUP-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=unsorted DisplayOrder'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=unsorted DisplayOrder; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=unsorted DisplayOrder]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=unsorted DisplayOrder; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=unsorted DisplayOrder; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=unsorted DisplayOrder] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. CAT-LOOKUP-0049 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0049 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=duplicate DisplayOrder values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=duplicate DisplayOrder values; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=duplicate DisplayOrder values]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=duplicate DisplayOrder values; Redis FAQ cache isolated; case input: operation=list collection; fixture=duplicate DisplayOrder values; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=duplicate DisplayOrder values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. CAT-LOOKUP-0050 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0050 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=duplicate DisplayOrder values [CAT-LOOKUP-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=duplicate DisplayOrder values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=duplicate DisplayOrder values; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=duplicate DisplayOrder values]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=duplicate DisplayOrder values; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=duplicate DisplayOrder values; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=duplicate DisplayOrder values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. CAT-LOOKUP-0051 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Unicode question and answer [CAT-LOOKUP-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0051 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Unicode question and answer [CAT-LOOKUP-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=Unicode question and answer'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=Unicode question and answer; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=Unicode question and answer]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=Unicode question and answer; Redis FAQ cache isolated; case input: operation=list collection; fixture=Unicode question and answer; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=Unicode question and answer] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. CAT-LOOKUP-0052 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Unicode question and answer [CAT-LOOKUP-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0052 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Unicode question and answer [CAT-LOOKUP-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=Unicode question and answer'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=Unicode question and answer; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=Unicode question and answer]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=Unicode question and answer; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=Unicode question and answer; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=Unicode question and answer] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. CAT-LOOKUP-0053 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=500-char question [CAT-LOOKUP-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0053 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=500-char question [CAT-LOOKUP-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=500-char question'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=500-char question; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=500-char question]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=500-char question; Redis FAQ cache isolated; case input: operation=list collection; fixture=500-char question; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=500-char question] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. CAT-LOOKUP-0054 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=500-char question [CAT-LOOKUP-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0054 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=500-char question [CAT-LOOKUP-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=500-char question'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=500-char question; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=500-char question]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=500-char question; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=500-char question; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=500-char question] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. CAT-LOOKUP-0055 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=long nvarchar(max) answer [CAT-LOOKUP-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0055 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=long nvarchar(max) answer [CAT-LOOKUP-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=long nvarchar(max) answer'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=long nvarchar(max) answer; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=long nvarchar(max) answer]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=long nvarchar(max) answer; Redis FAQ cache isolated; case input: operation=list collection; fixture=long nvarchar(max) answer; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=long nvarchar(max) answer] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. CAT-LOOKUP-0056 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=long nvarchar(max) answer [CAT-LOOKUP-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0056 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=long nvarchar(max) answer [CAT-LOOKUP-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=long nvarchar(max) answer'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=long nvarchar(max) answer; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=long nvarchar(max) answer]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=long nvarchar(max) answer; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=long nvarchar(max) answer; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=long nvarchar(max) answer] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. CAT-LOOKUP-0057 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=same question different IDs [CAT-LOOKUP-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0057 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=same question different IDs [CAT-LOOKUP-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=same question different IDs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=same question different IDs; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=same question different IDs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=same question different IDs; Redis FAQ cache isolated; case input: operation=list collection; fixture=same question different IDs; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=same question different IDs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. CAT-LOOKUP-0058 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=same question different IDs [CAT-LOOKUP-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0058 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=same question different IDs [CAT-LOOKUP-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=same question different IDs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=same question different IDs; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=same question different IDs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=same question different IDs; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=same question different IDs; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=same question different IDs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. CAT-LOOKUP-0059 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing first ID [CAT-LOOKUP-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0059 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing first ID [CAT-LOOKUP-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=existing first ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=existing first ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=existing first ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=existing first ID; Redis FAQ cache isolated; case input: operation=list collection; fixture=existing first ID; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=existing first ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. CAT-LOOKUP-0060 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing first ID [CAT-LOOKUP-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0060 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing first ID [CAT-LOOKUP-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=existing first ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=existing first ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=existing first ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=existing first ID; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=existing first ID; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=existing first ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. CAT-LOOKUP-0061 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing last ID [CAT-LOOKUP-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0061 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=existing last ID [CAT-LOOKUP-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=existing last ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=existing last ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=existing last ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=existing last ID; Redis FAQ cache isolated; case input: operation=list collection; fixture=existing last ID; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=existing last ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. CAT-LOOKUP-0062 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing last ID [CAT-LOOKUP-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0062 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=existing last ID [CAT-LOOKUP-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=existing last ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=existing last ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=existing last ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=existing last ID; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=existing last ID; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=existing last ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. CAT-LOOKUP-0063 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0063 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=missing positive ID [CAT-LOOKUP-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=missing positive ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=missing positive ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=missing positive ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=missing positive ID; Redis FAQ cache isolated; case input: operation=list collection; fixture=missing positive ID; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=missing positive ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. CAT-LOOKUP-0064 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0064 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=missing positive ID [CAT-LOOKUP-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=missing positive ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=missing positive ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=missing positive ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=missing positive ID; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=missing positive ID; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 FAQ item not found; no unrelated FAQ is returned [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=missing positive ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. CAT-LOOKUP-0065 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0065 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=list collection; fixture=ID zero [CAT-LOOKUP-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=ID zero'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=ID zero; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=ID zero · Redis FAQ cache isolated — operation=list collection; fixture=ID zero]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=ID zero · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=ID zero; Redis FAQ cache isolated; case input: operation=list collection; fixture=ID zero; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: SQL FAQ fixture=ID zero · Redis FAQ cache isolated — operation=list collection; fixture=ID zero] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. CAT-LOOKUP-0066 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0066 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=ID zero · Redis FAQ cache isolated] — operation=detail by ID; fixture=ID zero [CAT-LOOKUP-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=ID zero'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=ID zero; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=ID zero · Redis FAQ cache isolated — operation=detail by ID; fixture=ID zero]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=ID zero · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=ID zero; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=ID zero; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 FAQ item not found; no unrelated FAQ is returned [Đối chiếu cho biến thể: SQL FAQ fixture=ID zero · Redis FAQ cache isolated — operation=detail by ID; fixture=ID zero] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. CAT-LOOKUP-0067 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0067 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=list collection; fixture=negative ID [CAT-LOOKUP-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=negative ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=negative ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=negative ID · Redis FAQ cache isolated — operation=list collection; fixture=negative ID]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=negative ID · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=negative ID; Redis FAQ cache isolated; case input: operation=list collection; fixture=negative ID; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: SQL FAQ fixture=negative ID · Redis FAQ cache isolated — operation=list collection; fixture=negative ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. CAT-LOOKUP-0068 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0068 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=negative ID · Redis FAQ cache isolated] — operation=detail by ID; fixture=negative ID [CAT-LOOKUP-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=negative ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=negative ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=negative ID · Redis FAQ cache isolated — operation=detail by ID; fixture=negative ID]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=negative ID · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=negative ID; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=negative ID; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 FAQ item not found; no unrelated FAQ is returned [Đối chiếu cho biến thể: SQL FAQ fixture=negative ID · Redis FAQ cache isolated — operation=detail by ID; fixture=negative ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. CAT-LOOKUP-0069 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0069 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=Int32 maximum missing ID [CAT-LOOKUP-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=Int32 maximum missing ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=Int32 maximum missing ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=Int32 maximum missing ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=Int32 maximum missing ID; Redis FAQ cache isolated; case input: operation=list collection; fixture=Int32 maximum missing ID; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=Int32 maximum missing ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. CAT-LOOKUP-0070 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0070 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=Int32 maximum missing ID [CAT-LOOKUP-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=Int32 maximum missing ID'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=Int32 maximum missing ID; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=Int32 maximum missing ID]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=Int32 maximum missing ID; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=Int32 maximum missing ID; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 404 FAQ item not found; no unrelated FAQ is returned [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=Int32 maximum missing ID] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. CAT-LOOKUP-0071 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0071 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=cached FAQ list after 300 seconds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=cached FAQ list after 300 seconds; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=cached FAQ list after 300 seconds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=cached FAQ list after 300 seconds; Redis FAQ cache isolated; case input: operation=list collection; fixture=cached FAQ list after 300 seconds; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=cached FAQ list after 300 seconds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. CAT-LOOKUP-0072 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0072 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=cached FAQ list after 300 seconds [CAT-LOOKUP-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=cached FAQ list after 300 seconds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=cached FAQ list after 300 seconds; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=cached FAQ list after 300 seconds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=cached FAQ list after 300 seconds; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=cached FAQ list after 300 seconds; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=cached FAQ list after 300 seconds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. CAT-LOOKUP-0073 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache hit [CAT-LOOKUP-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0073 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache hit [CAT-LOOKUP-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=FAQ cache hit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ cache hit; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated — operation=list collection; fixture=FAQ cache hit]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=FAQ cache hit; Redis FAQ cache isolated; case input: operation=list collection; fixture=FAQ cache hit; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated — operation=list collection; fixture=FAQ cache hit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. CAT-LOOKUP-0074 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache hit [CAT-LOOKUP-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0074 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache hit [CAT-LOOKUP-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=FAQ cache hit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ cache hit; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ cache hit]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated] Fixture/data state: SQL FAQ fixture=FAQ cache hit; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=FAQ cache hit; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: SQL FAQ fixture=FAQ cache hit · Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ cache hit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. CAT-LOOKUP-0075 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0075 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=FAQ cache corrupt JSON fallback'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ cache corrupt JSON fallback; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ cache corrupt JSON fallback]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ cache corrupt JSON fallback; Redis FAQ cache isolated; case input: operation=list collection; fixture=FAQ cache corrupt JSON fallback; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ cache corrupt JSON fallback] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. CAT-LOOKUP-0076 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0076 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ cache corrupt JSON fallback [CAT-LOOKUP-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=FAQ cache corrupt JSON fallback'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ cache corrupt JSON fallback; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ cache corrupt JSON fallback]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ cache corrupt JSON fallback; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=FAQ cache corrupt JSON fallback; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ cache corrupt JSON fallback] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. CAT-LOOKUP-0077 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0077 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=FAQ order is ascending DisplayOrder'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ order is ascending DisplayOrder; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs; no body; no authentication required. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ order is ascending DisplayOrder]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ order is ascending DisplayOrder; Redis FAQ cache isolated; case input: operation=list collection; fixture=FAQ order is ascending DisplayOrder; exact request/event/action: GET /api/faqs; no body; no authentication required |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ order is ascending DisplayOrder] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. CAT-LOOKUP-0078 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0078 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ order is ascending DisplayOrder [CAT-LOOKUP-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=FAQ order is ascending DisplayOrder'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ order is ascending DisplayOrder; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ order is ascending DisplayOrder]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ order is ascending DisplayOrder; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=FAQ order is ascending DisplayOrder; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ order is ascending DisplayOrder] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. CAT-LOOKUP-0079 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0079 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=list collection; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=list collection; fixture=FAQ detail finds item via cached/full list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ detail finds item via cached/full list; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ detail finds item via cached/full list]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ detail finds item via cached/full list; Redis FAQ cache isolated; case input: operation=list collection; fixture=FAQ detail finds item via cached/full list; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; FAQ list sorted by DisplayOrder ascending; all Question/Answer data and display order are preserved [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=list collection; fixture=FAQ detail finds item via cached/full list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. CAT-LOOKUP-0080 — Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | CAT-LOOKUP-0080 |
| 3 | **Tên kiểm thử** | Tra cứu câu hỏi thường gặp (`/api/faqs`) [Redis FAQ cache isolated] — operation=detail by ID; fixture=FAQ detail finds item via cached/full list [CAT-LOOKUP-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'FAQ lookup' khi 'FAQ fixture × collection/detail' bằng dữ liệu 'operation=detail by ID; fixture=FAQ detail finds item via cached/full list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Catalog; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Seed chuẩn khi Preconditions không yêu cầu bộ rỗng: CategoryId=1; CAT-M1=2001, CAT-M2=2002, CAT-C1=3001, CAT-A1=9001; RecipeId 101/102/103/104; TipId 201/202/203/204; FAQId=1. Nếu Preconditions ghi fixture rỗng, không seed các row này. Điều kiện ban đầu: SQL FAQ fixture=FAQ detail finds item via cached/full list; Redis FAQ cache isolated |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo Free/Paid/query/lookup records và actor entitlement đúng TestData; ghi snapshot SQL và Redis ban đầu. 3) Thực hiện chính xác: GET /api/faqs/1 (or exact ID in TestData); no body. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ detail finds item via cached/full list]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture/data state: SQL FAQ fixture=FAQ detail finds item via cached/full list; Redis FAQ cache isolated; case input: operation=detail by ID; fixture=FAQ detail finds item via cached/full list; exact request/event/action: GET /api/faqs/1 (or exact ID in TestData); no body |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu đúng ID/count/order/filter/access metadata trong response; xác nhận các bảng SQL và outbox không đổi. Read-only case: không tạo/update/delete SQL row, outbox event hoặc cache version; chỉ cache key/TTL có thể được đọc/ghi theo đúng case. Expected theo source/acceptance: 200; detail equals the FAQ with requested ID found from complete ordered list/cache [Đối chiếu cho biến thể: Redis FAQ cache isolated — operation=detail by ID; fixture=FAQ detail finds item via cached/full list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FaqsController.GetAll/GetById; CatalogLookupService.GetFaqsAsync/GetFaqAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
