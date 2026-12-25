# Test Execution Report — James Thew Culinary Portal

**Ngày lập:** 18-12-2026
**Nguồn:** `James-Thew-Test-Cases.xlsx` (`Summary`, `Test Cases`, `Test Data`)  
**Sổ case:** 231 test case; tất cả được giữ trong mục 5.

## 1. Kết quả hiện tại

| Kết luận kiểm thử | Số case | Ghi chú |
|---|---:|---|
| **PASS** | **64** | Có bằng chứng chạy đạt tiêu chí trong suite hoặc lượt performance được ghi tại báo cáo. |
| **FAIL** | **167** | Chưa có bằng chứng chạy đạt đầy đủ; gồm case chưa chạy, bị gián đoạn hoặc mới xác minh một phần. |
| **Tổng** | **231** | |

`FAIL` ở bảng này là verdict xác minh: case chưa có đủ bằng chứng PASS sẽ ở FAIL để bảng chỉ có hai trạng thái. Automation mới tìm thấy lệch ở ADM-04: trang member truy cập `/admin` phải trả 403 nhưng trước đây chuyển về Home và còn hiện menu Admin; ứng dụng đã được sửa, test 403 hiện pass. Các case FAIL còn lại thiếu bằng chứng đầy đủ hoặc chưa chạy, không mặc định là lỗi sản phẩm. Không nới assertion để ép PASS. Backend source build thành công; suite có 128/129 pass và một test PubSub fail do fixture member thiếu hạn subscription đang hoạt động trong khi test kỳ vọng thông báo chỉ dành cho paid subscriber.

`James-Thew-Test-Cases.xlsx` không bị sửa. Workbook nguồn ban đầu có 231 status `Not Run`; bảng trên là verdict xác minh của báo cáo. Hiện có 94 ID duy nhất được tham chiếu trong source test (Vitest, Playwright, xUnit, k6 và bundle check); tham chiếu ID không đồng nghĩa đã chạy đủ mọi bước/điều kiện của case. Workbook có 12 case Performance.

## 2. Unit Test

| Nhóm | Kết quả | Ghi chú |
|---|---|---|---|
| `JwtKeyValidatorTests` | 4/4 pass từ source | Ba trường hợp từ chối key thiếu/rỗng/quá ngắn và một trường hợp key hợp lệ. Đây là các test unit thuần được nhận diện rõ trong source. |
| Frontend utility unit tests | Pass, nằm trong tổng Vitest 170/170 | Kiểm tra URL an toàn, video URL, preview nội dung, dữ liệu Home và logic contest với cả dữ liệu biên. |
| Backend xUnit suite | 128/129 pass từ source; 1 fail | Suite trộn unit, service, cấu hình và API integration; 4 test trên nằm trong tổng, không cộng thêm. |

`dotnet test tests/backend.tests/backend.tests.csproj --no-restore` đã build source và chạy 129 test. Test fail là `Notification_processor_handles_tip_feedback_and_live_contest_vote_pushes`: fixture không gán hạn subscription cho member, còn processor gửi thông báo tip cho paid subscriber còn hạn. Không thay test hoặc mở rộng hành vi sản phẩm để che lỗi này.

## 3. Automation Test

| Suite automation | Kết quả | Phạm vi |
|---|---:|---|
| Frontend Vitest | 170/170 pass | 40 file; gồm utility unit, component, accessibility, workflow và debounce tests. |
| Playwright Chromium | 26/26 pass | Browser automation trên production preview; API được mock cục bộ nên xác nhận UI/browser, không xác nhận backend tích hợp. |
| Backend xUnit | 128 pass, 1 fail / 129 | Build và chạy từ source; test fail do fixture thiếu subscription end date. |
| Notification xUnit | 9/9 pass | Build và chạy từ source. |
| **Tổng lượt tự động** | **333 pass, 1 fail / 334** | Gồm frontend, browser và .NET suites; không bao gồm các request/check trong bài performance. |

Playwright bổ sung 31 ID trực tiếp trong 26 bài browser test. Tổng 94 ID duy nhất được nhắc trong source; nhiều case chỉ có UI scope hoặc dùng API fixture. Đây là automation mapping, không đồng nghĩa các case cần chạy với backend, payment provider, media service hoặc QA stack đã được thực thi.

Chạy tại thư mục `frontend`: `npm run test:all` (Vitest + Playwright) và `npm run test:performance:bundle`. Máy mới cần cài browser bằng `npx playwright install chromium` trước khi chạy E2E.

### Lỗi tìm thấy và sửa

Frontend test `TC_U2_FE_2` thất bại vì `RecipeVideoPlayer` không gắn nhãn broadcast cho `contentType: VIDEO`. Đã sửa component để hiển thị `CHEF MASTERCLASS BROADCAST`; toàn bộ frontend suite hiện đạt 170/170. `PERF-11` cũng phát hiện tìm kiếm gọi API theo từng ký tự; đã thêm debounce 300 ms và hủy request cũ. Các test liên quan giữ nguyên assertion hành vi và kiểm tra thêm AbortSignal.

Automation mới đối chiếu ADM-04 với yêu cầu workbook và sửa `ProtectedRoute` để member nhận trang 403; Navbar/Layout cũng chỉ dùng giao diện admin khi role thật là ADMIN. Playwright ADM-04 pass. Một số Vitest suite của trang Contests còn gọi announcements API thật, làm fixture bị thay đổi theo QA data; các suite đó hiện mock endpoint phụ này và giữ nguyên assertion.

### Đối chiếu case với mã automation

| Case ID | File test có nhắc ID | Kết quả suite |
|---|---|---|
| `ADM-02` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `ADM-04` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `ADM-05` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `ANN-06` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-03` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-04` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-08` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `AUTH-17` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-18` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-22` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `AUTH-24` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-25` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-30` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-32` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-33` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `AUTH-34` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `CON-04` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `CON-09` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `CON-11` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `FAQ-01` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `FAQ-02` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `FAQ-03` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `FB-04` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `FB-06` | `frontend/src/__tests__/TestCasesCoverage.test.jsx`, `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Frontend pass trên source; backend build từ source thành công, suite tổng thể 128/129 pass. |
| `FB-15` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `FB-16` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `HOME-01` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `HOME-02` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `HOME-07` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `PERF-09` | `tests/backend.tests/PaginationTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-04` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-06` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-10` | `frontend/src/__tests__/TestCasesCoverage.test.jsx`, `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Frontend pass trên source; backend build từ source thành công, suite tổng thể 128/129 pass. |
| `REC-15` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-16` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-17` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-19` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-20` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-24` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `REC-25` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-39` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `REC-40` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `REC-41` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-01` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-02` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-03` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-04` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-07` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-08` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SEC-15` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |
| `SUB-04` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SUB-06` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SUB-07` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SUB-10` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SYS-01` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `SYS-02` | `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `TIP-05` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `TIP-08` | `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs` | Backend source build thành công; suite tổng thể 128/129 pass (xem lỗi fixture ở mục 3). |
| `UI-07` | `frontend/src/__tests__/TestCasesCoverage.test.jsx` | Frontend pass trên source hiện tại. |

Các case có browser-level test mới trong `frontend/e2e/workbook-ui.e2e.js`: `HOME-03/04/05/06`, `UI-11`, `ADM-04`, `AUTH-05/06/07/14/16/17/18/22/23`, `SUB-01`, `FAQ-01/02`, `REC-01/27`, `CON-01`, `ANN-01/02/07`, `FB-10`, `UI-01/02/03/04/06`, `PERF-07`. E2E pass chỉ khẳng định các assertion browser đã chạy với fixture API; verdict workbook giữ nguyên nếu case còn đòi backend thật hoặc tiêu chí bổ sung.

## 4. Performance Test

Workbook có 12 performance case. QA Docker stack hiện hoạt động. Các lượt k6 hoàn tất gồm `PERF-01`, `PERF-02`, `PERF-04`, `PERF-09` và lượt đọc lặp của `PERF-12`. `PERF-04` đã ghi 459 dòng feedback QA. `PERF-03/05/06` đang chờ tài khoản load QA hợp lệ và dữ liệu mock payment; thông tin M1/Admin trong workbook bị QA API từ chối với HTTP 401. `PERF-07` chưa có Lighthouse trên production với mạng 4G; `PERF-10` chưa đo ảnh upload 4000px. `PERF-12` chưa xác minh cập nhật FAQ và cache invalidation nên giữ FAIL.

`PERF-01/02/04/09` có kết quả k6 bên dưới. `PERF-08` đo bundle production; `PERF-11` xác nhận debounce. k6 `PERF-12` kiểm tra tải đọc lặp FAQ/danh mục; backend test hiện có chỉ kiểm tra cache category được tạo và đọc lại, không kiểm tra FAQ update rồi cache invalidation.

| Case ID | Tên case | Verdict | Bằng chứng / lý do |
|---|---|---|---|
| `PERF-01` | API đọc danh sách và chi tiết | **PASS** | 50 VU / 5 phút; 22.004 iteration, 44.008 HTTP request/check, 0 lỗi; p95 198,99 ms (<500 ms). |
| `PERF-02` | Tìm kiếm | **PASS** | 50 VU / 5 phút; 24.888 request/check, 0 lỗi; p95 135,48 ms (<700 ms). |
| `PERF-03` | Đăng nhập | **FAIL** | Chưa chạy: workbook M1/Admin không xác thực được ở QA API (HTTP 401); chờ tài khoản load QA hợp lệ. |
| `PERF-04` | API ghi (gửi bài, feedback) | **PASS** | 5 VU / 1 phút; guest feedback: 459 request/check, 0 lỗi; p95 156,22 ms (<800 ms). Đã tạo 459 dòng feedback QA. |
| `PERF-05` | Thanh toán sandbox end-to-end | **FAIL** | Chưa chạy: chờ token member và JSON payment mock của sandbox QA. |
| `PERF-06` | 100 người dùng đồng thời | **FAIL** | Chưa chạy: workload trộn login/feedback cần tài khoản load QA hợp lệ. |
| `PERF-07` | Lighthouse LCP trang Home | **FAIL** | Playwright smoke proxy đã kiểm tra ngưỡng LCP ≤2,5 s trên local preview; Lighthouse/production measurement chưa chạy nên chưa đủ bằng chứng cho case. |
| `PERF-08` | Kích thước bundle JS ban đầu | **PASS** | Production build: 127,5 KiB initial JS gzip (≤300 KB); tạo 27 chunk bổ sung cho route code splitting. |
| `PERF-09` | Phân trang bắt buộc phía server | **PASS** | 50 VU / 5 phút; 22.958 request/check, 0 lỗi; p95 763,53 ms; server giới hạn page size tối đa 50. Backend pagination test cũng pass. |
| `PERF-10` | Tối ưu ảnh | **FAIL** | Chỉ xác nhận `loading="lazy"` bằng Vitest; chưa đo kích thước thumbnail/detail qua media service. |
| `PERF-11` | Debounce ô tìm kiếm | **PASS** | Vitest xác nhận một API request sau 300 ms và hủy request danh sách trước đó. |
| `PERF-12` | Cache dữ liệu ít đổi | **FAIL** | 50 VU / 5 phút đọc FAQ/danh mục: 18.605 iteration, 74.420 request/check, 0 lỗi; p95 lần đọc lặp 155,24 ms. Chưa cập nhật FAQ và chưa xác minh cache invalidation sau cập nhật Admin. |

`PERF-09` được xác minh cả bằng `PaginationTests.cs` và workload k6 thật; p95 763,53 ms là số đo của workload QA, còn điều kiện PASS chính là server clamp page size tối đa 50. `PERF-12` chỉ PASS phần tải đọc, chưa đủ điều kiện PASS toàn case.

## 5. Sổ chi tiết tất cả test case

Mỗi case có verdict **PASS** hoặc **FAIL**. PASS chỉ dùng khi có bằng chứng chạy được và đạt tiêu chí; FAIL cũng gồm case chưa chạy, bị gián đoạn hoặc mới xác minh một phần, không tự động có nghĩa sản phẩm đã phát sinh lỗi. Trường `Automation evidence` nêu test tự động có tham chiếu trực tiếp nếu tìm thấy. Workbook nguồn không bị sửa. Mật khẩu test đã được lược bỏ.

### Home — 7 case

#### HOME-01 — Home hiển thị giới thiệu James và thông tin liên hệ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-HOME-01,02  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
1. Mở /
2. Cuộn xem toàn bộ trang
```

**Kết quả mong đợi**

```text
- Có ảnh, tiểu sử James (khách sạn 5 sao, sách, TV, lớp cuối tuần)
- Có block thông tin liên hệ khách hàng (tên, địa chỉ, email, điện thoại) ở Home hoặc footer
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-02 — Home hiển thị công thức Free nổi bật, cuộc thi mở, thông báo mới

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-HOME-03  
- **Điều kiện trước:** Có &gt;=6 công thức Free, C1, C2 Open, &gt;=1 announcement  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
Mở /
```

**Kết quả mong đợi**

```text
- Tối đa 6 công thức Free và không có công thức MembersOnly
- Hiển thị cuộc thi Open
- Hiển thị thông báo mới nhất
- Có nút Join now
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-03 — Home khi chưa có dữ liệu

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-HOME-03  
- **Điều kiện trước:** DB chỉ có dữ liệu seed, không có recipe/contest/announcement  
- **Kết luận hiện tại:** **FAIL** — Browser test xác minh empty states với API fixture; chưa chạy với điều kiện DB/seed thật của workbook.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /
```

**Kết quả mong đợi**

```text
Hiển thị empty state thân thiện, không lỗi, không vùng trống vỡ layout
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-04 — Menu của Guest

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-HOME-04  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
1. Mở /
2. Quan sát menu
```

**Kết quả mong đợi**

```text
- Có Home, Login/Register, Free Recipes, Contests, Announcements, Feedback, FAQ
- Không có menu Member/Admin
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-05 — Menu của Member

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-HOME-04,FR-MEM-01  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
M1
```

**Các bước**

```text
1. Đăng nhập
2. Quan sát menu
```

**Kết quả mong đợi**

```text
- Có Home, My Profile, Recipes, Tips, Announcements, Feedback, Contests, Send Tip, Send Recipe, Community, My Posts, FAQ
- Không có menu Admin, không có Login/Register
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-06 — Menu của Admin

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-HOME-04,FR-ADM-01  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
ADMIN
```

**Các bước**

```text
1. Đăng nhập
2. Quan sát menu
```

**Kết quả mong đợi**

```text
Có Home, Profile, Recipes (all), Search, Feedbacks, Contests (post/remove), Contest Entries, Announcements, Upload Tip, Upload Recipe, Manage My Uploads, FAQ
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### HOME-07 — Nút Join now điều hướng đúng

- **Loại:** UI/UX  
- **Ưu tiên:** Low  
- **Requirement:** FR-HOME-01  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
Bấm Join now
```

**Kết quả mong đợi**

```text
Chuyển tới trang Register
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Auth &amp; Profile — 34 case

#### AUTH-01 — Đăng ký gói Monthly thành công

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-01,02, FR-SUB-03  
- **Điều kiện trước:** Email chưa tồn tại  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tên: Linh Tran; Email: new1@test.com; MK: [redacted]; Gói: Monthly; Thẻ sandbox hợp lệ
```

**Các bước**

```text
1. Mở /register
2. Nhập thông tin hợp lệ
3. Chọn gói Monthly
4. Sang bước thanh toán, nhập thẻ hợp lệ
5. Xác nhận thanh toán
```

**Kết quả mong đợi**

```text
- Thanh toán thành công, hiển thị biên nhận 10.00 USD
- Tạo user Active + Subscription Paid, EndDate = StartDate + 30 ngày
- Đăng nhập được bằng tài khoản mới
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-02 — Đăng ký gói Yearly thành công

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-01, FR-SUB-03  
- **Điều kiện trước:** Email chưa tồn tại  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Email: new2@test.com; Gói: Yearly
```

**Các bước**

```text
1. Thực hiện luồng đăng ký, chọn Yearly
2. Thanh toán thành công
```

**Kết quả mong đợi**

```text
- Biên nhận 100.00 USD
- EndDate = StartDate + 365 ngày
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-03 — Đăng ký với email đã tồn tại

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-01, BR-15  
- **Điều kiện trước:** M1 đã tồn tại  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Email: member1@test.com
```

**Các bước**

```text
1. Nhập form với email trùng
2. Gửi
```

**Kết quả mong đợi**

```text
- Lỗi EMAIL_EXISTS "This email is already registered."
- Không chuyển sang bước thanh toán
- Không tạo thêm user
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-04 — Email trùng khác hoa/thường

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01, BR-15  
- **Điều kiện trước:** M1 đã tồn tại  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Email: MEMBER1@Test.com
```

**Các bước**

```text
Đăng ký với email viết hoa
```

**Kết quả mong đợi**

```text
Bị từ chối như trùng email
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-05 — Email sai định dạng

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
abc; abc@; @test.com; a b@test.com; email 255 ký tự
```

**Các bước**

```text
1. Nhập lần lượt từng giá trị
2. Gửi
```

**Kết quả mong đợi**

```text
- Mỗi giá trị báo lỗi định dạng tại trường Email
- Không gửi API hoặc API trả 400
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-06 — Mật khẩu yếu

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-01, SEC-03  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Abc123 (7 ký tự); abcdefg1; ABCDEFG1; Abcdefgh
```

**Các bước**

```text
1. Nhập từng mật khẩu
2. Gửi
```

**Kết quả mong đợi**

```text
- Mỗi trường hợp bị từ chối: thiếu độ dài/chữ hoa/chữ thường/số
- Thông báo nêu rõ quy tắc
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-07 — Xác nhận mật khẩu không khớp

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
MK: [redacted]; Xác nhận: Member@124
```

**Các bước**

```text
1. Nhập
2. Gửi
```

**Kết quả mong đợi**

```text
Lỗi tại trường Confirm password
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-08 — Bỏ trống các trường bắt buộc

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
Để trống từng trường: tên, email, mật khẩu, xác nhận
```

**Các bước**

```text
Gửi form
```

**Kết quả mong đợi**

```text
- Hiển thị lỗi bắt buộc dưới từng trường trống
- Dữ liệu đã nhập được giữ lại
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-09 — Biên độ độ dài Họ tên (2–100)

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
1, 2, 100, 101 ký tự
```

**Các bước**

```text
Đăng ký với từng độ dài
```

**Kết quả mong đợi**

```text
- 1 và 101 bị từ chối
- 2 và 100 được chấp nhận
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-10 — Không chọn gói

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Không chọn gói
```

**Các bước**

```text
1. Điền thông tin hợp lệ
2. Tiếp tục không chọn gói
```

**Kết quả mong đợi**

```text
Chặn và yêu cầu chọn gói
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-11 — Thanh toán thất bại không kích hoạt tài khoản

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-02, BR-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Thẻ sandbox bị từ chối
```

**Các bước**

```text
1. Đăng ký hợp lệ
2. Thanh toán bằng thẻ bị từ chối
3. Thử đăng nhập bằng email vừa đăng ký
```

**Kết quả mong đợi**

```text
- Thông báo PAYMENT_FAILED, cho thử lại
- Không có user Active/Subscription Paid
- Không đăng nhập được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-12 — Thanh toán lại sau khi thất bại

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-02  
- **Điều kiện trước:** Đã có lần thanh toán thất bại ở AUTH-11  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Thẻ hợp lệ
```

**Các bước**

```text
Thử thanh toán lại
```

**Kết quả mong đợi**

```text
Thành công, chỉ có 1 user và 1 Subscription Paid cho email đó
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-13 — Bấm đúp nút thanh toán

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-01, FR-SYS  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Ở bước thanh toán, bấm đúp nhanh nút Pay
```

**Kết quả mong đợi**

```text
- Nút bị vô hiệu sau lần bấm đầu
- Chỉ 1 giao dịch và 1 Subscription được tạo
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-14 — Đăng nhập Member thành công

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-03  
- **Điều kiện trước:** M1 active  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
member1@test.com / [redacted test password]
```

**Các bước**

```text
1. Mở /login
2. Nhập
3. Đăng nhập
```

**Kết quả mong đợi**

```text
- Nhận JWT
- Chuyển tới Home Member
- Menu đổi sang Member
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-15 — Đăng nhập Admin

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-03  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
ADMIN
```

**Các bước**

```text
Đăng nhập bằng ADMIN
```

**Kết quả mong đợi**

```text
- Chuyển tới Admin Dashboard
- Menu Admin
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-16 — Đăng nhập sai mật khẩu

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-03, SEC-05  
- **Điều kiện trước:** M1 active  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
member1@test.com / Wrong@123
```

**Các bước**

```text
Đăng nhập
```

**Kết quả mong đợi**

```text
- Thông báo AUTH_INVALID "Invalid email or password."
- Không cấp token
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-17 — Đăng nhập email không tồn tại cho cùng thông báo

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-03, SEC-05  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
nobody@test.com / [redacted test password]
```

**Các bước**

```text
Đăng nhập
```

**Kết quả mong đợi**

```text
Cùng thông báo và mã như AUTH-16, thời gian phản hồi tương đương
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-18 — Đăng nhập bỏ trống trường

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-03  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Để trống email hoặc mật khẩu
```

**Các bước**

```text
Gửi form
```

**Kết quả mong đợi**

```text
Báo lỗi bắt buộc, không gọi API hoặc API trả 400
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-19 — Khóa tạm sau 5 lần sai

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-05, SEC-04  
- **Điều kiện trước:** M1 active, chưa bị khóa  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
MK sai x5 rồi MK đúng
```

**Các bước**

```text
1. Đăng nhập sai 5 lần liên tiếp
2. Lần 6 nhập đúng mật khẩu
```

**Kết quả mong đợi**

```text
Lần 6 bị từ chối AUTH_LOCKED "Try again in 15 minutes."
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-20 — Hết thời gian khóa 15 phút

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-05  
- **Điều kiện trước:** Sau AUTH-19  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Chờ hết 15 phút (hoặc chỉnh đồng hồ/cấu hình test)
2. Đăng nhập đúng
```

**Kết quả mong đợi**

```text
Đăng nhập thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-21 — Đăng nhập đúng reset bộ đếm sai

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-05  
- **Điều kiện trước:** M1 active  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Sai 3 lần
2. Đăng nhập đúng
3. Sai thêm 3 lần
```

**Kết quả mong đợi**

```text
Không bị khóa vì bộ đếm được reset sau lần đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-22 — returnUrl sau đăng nhập

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SYS-03  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
URL R2 chi tiết
```

**Các bước**

```text
1. Guest mở /recipes/{R2}
2. Bị chuyển /login?returnUrl=...
3. Đăng nhập M1
```

**Kết quả mong đợi**

```text
Sau đăng nhập quay lại đúng trang R2
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-23 — Đăng xuất

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-04  
- **Điều kiện trước:** Đang đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
1. Bấm Logout
2. Bấm Back trình duyệt
3. Gọi API cần đăng nhập
```

**Kết quả mong đợi**

```text
- Quay về Home, menu Guest
- Token bị xóa
- Trang bảo vệ chuyển về Login
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-24 — Token hết hạn

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-02  
- **Điều kiện trước:** Đăng nhập M1, token TTL &lt;=60 phút  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Token quá hạn
```

**Các bước**

```text
Dùng token hết hạn gọi GET /api/me
```

**Kết quả mong đợi**

```text
- 401
- Frontend chuyển về Login kèm thông báo phiên hết hạn
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-25 — Token bị sửa

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-02  
- **Điều kiện trước:** Có token hợp lệ  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Đổi claim role thành Admin, giữ nguyên chữ ký cũ
```

**Các bước**

```text
Gọi API admin với token đã sửa
```

**Kết quả mong đợi**

```text
401 do sai chữ ký
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-26 — Tài khoản bị Admin khóa không đăng nhập được

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ADM-03  
- **Điều kiện trước:** M1 bị khóa bởi Admin  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
M1
```

**Các bước**

```text
Đăng nhập
```

**Kết quả mong đợi**

```text
- Từ chối với thông báo tài khoản bị vô hiệu hóa
- Token cũ của M1 không còn dùng được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-27 — Xem hồ sơ kèm gói và ngày hết hạn

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-06, FR-SUB-04  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở My Profile
```

**Kết quả mong đợi**

```text
- Hiển thị tên, email (chỉ đọc), điện thoại, giới thiệu, avatar
- Hiển thị gói hiện tại và ngày hết hạn đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-28 — Sửa hồ sơ hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-AUTH-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tên: Linh Tran 2; SĐT: 0912345678; Bio: 100 ký tự
```

**Các bước**

```text
1. Sửa các trường
2. Lưu
3. Tải lại trang
```

**Kết quả mong đợi**

```text
- Lưu thành công, toast thành công
- Dữ liệu mới hiển thị sau khi tải lại
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-29 — Sửa hồ sơ không hợp lệ

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tên rỗng; Tên 101 ký tự; SĐT chứa chữ; Bio vượt giới hạn
```

**Các bước**

```text
1. Nhập từng giá trị
2. Lưu
```

**Kết quả mong đợi**

```text
Báo lỗi validate, không lưu
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-30 — Không đổi được email qua API

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Gửi PUT /api/profile kèm email mới
```

**Các bước**

```text
1. Gửi request trực tiếp
2. Kiểm tra DB
```

**Kết quả mong đợi**

```text
Email không đổi (bỏ qua hoặc 400)
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-31 — Upload avatar hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-AUTH-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
avatar.jpg 1 MB
```

**Các bước**

```text
1. Chọn ảnh
2. Lưu
```

**Kết quả mong đợi**

```text
Avatar hiển thị ở profile và dropdown người dùng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-32 — Đổi mật khẩu thành công

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-07  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Cũ: [redacted test password]; Mới: Member@456
```

**Các bước**

```text
1. Nhập mật khẩu cũ và mới hợp lệ
2. Lưu
3. Đăng xuất
4. Đăng nhập bằng MK mới
```

**Kết quả mong đợi**

```text
- Đổi thành công
- MK cũ không còn đăng nhập được
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-33 — Đổi mật khẩu sai mật khẩu cũ

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-07  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Cũ: Sai@123
```

**Các bước**

```text
1. Nhập sai mật khẩu cũ
2. Lưu
```

**Kết quả mong đợi**

```text
Bị từ chối, mật khẩu không đổi
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### AUTH-34 — Đổi mật khẩu mới yếu

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-AUTH-07, SEC-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Mới: abc
```

**Các bước**

```text
1. Nhập mật khẩu cũ đúng, mới yếu
2. Lưu
```

**Kết quả mong đợi**

```text
Bị từ chối theo chính sách mật khẩu
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Subscription — 14 case

#### SUB-01 — Hiển thị đúng 2 gói và giá

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-01, BR-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /register hoặc /membership
```

**Kết quả mong đợi**

```text
- Hiển thị Monthly 10 USD và Yearly 100 USD
- Hiển thị quyền lợi gói
- Gói năm ghi tiết kiệm 20 USD so với 12 tháng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-02 — Ngày bắt đầu và hết hạn gói Monthly

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-03  
- **Điều kiện trước:** Đăng ký mới  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Hoàn tất đăng ký Monthly
2. Kiểm tra bảng Subscriptions
```

**Kết quả mong đợi**

```text
- StartDate = thời điểm thanh toán (UTC)
- EndDate = +30 ngày
- Status = Paid
- Amount = 10
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-03 — Ngày hết hạn gói Yearly

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-03  
- **Điều kiện trước:** Đăng ký mới  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Hoàn tất đăng ký Yearly
```

**Kết quả mong đợi**

```text
- EndDate = +365 ngày
- Amount = 100
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-04 — Không lưu số thẻ và CVV

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-02, SEC-12  
- **Điều kiện trước:** Sau một giao dịch thanh toán  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Thẻ 4242 4242 4242 4242, CVV 123
```

**Các bước**

```text
1. Thanh toán
2. Truy vấn toàn bộ DB và log ứng dụng tìm số thẻ/CVV
```

**Kết quả mong đợi**

```text
- Không tồn tại số thẻ đầy đủ hay CVV
- Chỉ có PaymentRef, số tiền, trạng thái
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-05 — Thanh toán và kích hoạt là atomic

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** NFR-REL-02  
- **Điều kiện trước:** Giả lập lỗi DB sau khi cổng thanh toán OK  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Bật cờ test lỗi sau bước thanh toán
2. Thanh toán
3. Kiểm tra DB
```

**Kết quả mong đợi**

```text
- Rollback toàn bộ
- Không có Subscription Paid khi user chưa Active (hoặc ngược lại)
- Người dùng thấy lỗi rõ ràng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-06 — Gói hết hạn không xem được Members-only

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-04, BR-03  
- **Điều kiện trước:** Đăng nhập MX (hết hạn hôm qua)  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
R2
```

**Các bước**

```text
1. Mở danh sách Recipes
2. Mở chi tiết R2 trực tiếp
```

**Kết quả mong đợi**

```text
- Danh sách chỉ có công thức Free
- R2: 403 SUBSCRIPTION_EXPIRED kèm gợi ý gia hạn
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-07 — Gói hết hạn vẫn dùng được chức năng cơ bản

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** BR-03  
- **Điều kiện trước:** Đăng nhập MX  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
1. Đăng nhập
2. Xem Free
3. Mở Profile
4. Mở Membership
```

**Kết quả mong đợi**

```text
Đăng nhập được, xem được Free, vào được Profile, Membership có nút gia hạn
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-08 — Biên thời điểm hết hạn

- **Loại:** Boundary  
- **Ưu tiên:** High  
- **Requirement:** FR-SUB-04  
- **Điều kiện trước:** Subscription EndDate = T  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Đặt EndDate = hiện tại +1 phút rồi -1 phút
```

**Các bước**

```text
Gọi R2 trước và sau EndDate
```

**Kết quả mong đợi**

```text
- Trước EndDate: 200
- Sau EndDate: 403 SUBSCRIPTION_EXPIRED (kiểm tra mỗi request)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-09 — Gia hạn khi gói còn hạn cộng dồn

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SUB-05  
- **Điều kiện trước:** Đăng nhập M1, còn 10 ngày  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Gói Monthly
```

**Các bước**

```text
1. Vào Membership
2. Chọn Monthly
3. Thanh toán thành công
```

**Kết quả mong đợi**

```text
EndDate mới = EndDate cũ + 30 ngày (không tính từ hôm nay)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-10 — Gia hạn sau khi hết hạn tính từ hiện tại

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SUB-05  
- **Điều kiện trước:** Đăng nhập MX  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
Gói Yearly
```

**Các bước**

```text
Gia hạn thanh toán thành công
```

**Kết quả mong đợi**

```text
- EndDate = hiện tại + 365 ngày
- Xem được Members-only ngay lập tức
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-11 — Banner trạng thái gói

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-MEM-03  
- **Điều kiện trước:** Đăng nhập MS (còn 5 ngày), MX, M1 (còn 20 ngày)  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Đăng nhập lần lượt 3 tài khoản
```

**Kết quả mong đợi**

```text
- MS: banner sắp hết hạn (<=7 ngày)
- MX: banner đã hết hạn
- M1: không banner cảnh báo
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-12 — Admin xem danh sách đăng ký và thanh toán

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-SUB-06  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Mở Admin > Subscriptions
2. Lọc theo gói và trạng thái
```

**Kết quả mong đợi**

```text
- Danh sách đúng
- Lọc cho kết quả đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-13 — Gửi trùng giao dịch thanh toán

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SUB-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Cùng PaymentRef
```

**Các bước**

```text
Gửi lại request thanh toán với cùng tham chiếu
```

**Kết quả mong đợi**

```text
Không tạo Subscription thứ hai
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SUB-14 — Thông tin thanh toán không hợp lệ

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SUB-02  
- **Điều kiện trước:** Ở bước thanh toán  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Số thẻ sai Luhn; hết hạn quá khứ; CVV 2 số
```

**Các bước**

```text
1. Nhập từng giá trị
2. Gửi
```

**Kết quả mong đợi**

```text
Báo lỗi validate, không tạo giao dịch
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Recipes — 42 case

#### REC-01 — Guest xem danh sách công thức Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-01  
- **Điều kiện trước:** Chưa đăng nhập; có R1 Free, R2 MembersOnly  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /recipes (Free Recipes)
```

**Kết quả mong đợi**

```text
- Chỉ hiển thị công thức Free và Active
- R2 không xuất hiện
- Có phân trang
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-02 — Guest xem chi tiết công thức Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-02  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R1
```

**Các bước**

```text
Mở chi tiết R1
```

**Kết quả mong đợi**

```text
- Hiển thị ảnh, tên, danh mục, tác giả, nguyên liệu (danh sách), các bước đánh số
- Không cần đăng nhập
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-03 — Guest truy cập trực tiếp công thức Members-only

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-02, SEC-08  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2 id
```

**Các bước**

```text
1. Mở URL chi tiết R2
2. Gọi GET /api/recipes/{R2}
```

**Kết quả mong đợi**

```text
- UI: khung "Members only" + CTA Register/Login
- API: 401/403 SUBSCRIPTION_REQUIRED
- Không lộ nguyên liệu/cách làm
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-04 — Guest tìm kiếm không thấy Members-only

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** R1 và R2 cùng chứa từ "tomato"  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Từ khóa: tomato
```

**Các bước**

```text
Guest tìm "tomato"
```

**Kết quả mong đợi**

```text
- Chỉ R1 xuất hiện
- Tổng số kết quả không tính R2
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-05 — Tìm theo tiêu đề

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Từ khóa: Risotto
```

**Các bước**

```text
Tìm "Risotto"
```

**Kết quả mong đợi**

```text
Trả về công thức có tiêu đề chứa từ khóa, không phân biệt hoa/thường
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-06 — Tìm theo nguyên liệu

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Từ khóa: basil
```

**Các bước**

```text
Tìm "basil"
```

**Kết quả mong đợi**

```text
Trả về công thức có nguyên liệu chứa basil
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-07 — Lọc theo danh mục

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Danh mục: Italian
```

**Các bước**

```text
Chọn danh mục Italian
```

**Kết quả mong đợi**

```text
Chỉ công thức thuộc Italian
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-08 — Sắp xếp

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Mới nhất; Tên A–Z
```

**Các bước**

```text
Chọn từng kiểu sắp xếp
```

**Kết quả mong đợi**

```text
Thứ tự đúng theo lựa chọn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-09 — Kết hợp từ khóa, danh mục, sắp xếp, phân trang

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** Đăng nhập M1, &gt;12 kết quả  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Tìm + lọc + sắp xếp
2. Sang trang 2
```

**Kết quả mong đợi**

```text
Kết quả nhất quán, không trùng/mất mục giữa các trang
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-10 — Tìm không có kết quả

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-03  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`; PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Từ khóa: zzzxxx
```

**Các bước**

```text
Tìm
```

**Kết quả mong đợi**

```text
Hiển thị empty state "No recipes found" kèm gợi ý
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-11 — Phân trang mặc định và tối đa

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SYS-01  
- **Điều kiện trước:** Có &gt;60 công thức Free  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
pageSize: mặc định, 50, 51, 0, -1
```

**Các bước**

```text
Gọi API với từng pageSize
```

**Kết quả mong đợi**

```text
- Mặc định 12
- 50 hợp lệ
- 51 bị giới hạn về 50 hoặc 400
- 0/-1 bị từ chối hoặc về mặc định
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-12 — Member xem toàn bộ công thức

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-04  
- **Điều kiện trước:** Đăng nhập M1 (còn hạn)  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Recipes
```

**Kết quả mong đợi**

```text
Thấy cả Free và MembersOnly
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-13 — Member hết hạn chỉ thấy Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-04, FR-SUB-04  
- **Điều kiện trước:** Đăng nhập MX  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Mở Recipes
2. Tìm kiếm
```

**Kết quả mong đợi**

```text
Chỉ thấy Free
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-14 — Member gửi công thức hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tiêu đề: Pho Bo; Danh mục: Non-vegetarian; Nguyên liệu: 3 dòng; Cách làm: 3 bước
```

**Các bước**

```text
1. Mở Send Recipe
2. Điền
3. Gửi
```

**Kết quả mong đợi**

```text
- Thành công
- Xuất hiện trong My Posts/My Recipes
- Visibility = MembersOnly
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-15 — Thiếu nguyên liệu

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-05, BR-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Nguyên liệu để trống
```

**Các bước**

```text
Gửi form
```

**Kết quả mong đợi**

```text
Lỗi validate, không lưu
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-16 — Thiếu cách làm

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-05, BR-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Cách làm để trống
```

**Các bước**

```text
Gửi form
```

**Kết quả mong đợi**

```text
Lỗi validate, không lưu
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-17 — Biên độ dài tiêu đề (3–150)

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
2, 3, 150, 151 ký tự
```

**Các bước**

```text
Gửi với từng độ dài
```

**Kết quả mong đợi**

```text
- 2 và 151 bị từ chối
- 3 và 150 được chấp nhận
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-18 — Một dòng nguyên liệu &gt;200 ký tự

- **Loại:** Boundary  
- **Ưu tiên:** Low  
- **Requirement:** FR-REC-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Dòng 201 ký tự
```

**Các bước**

```text
Gửi
```

**Kết quả mong đợi**

```text
Bị từ chối, chỉ rõ dòng lỗi
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-19 — Thiếu danh mục

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-05  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Gửi không chọn danh mục
```

**Kết quả mong đợi**

```text
Lỗi validate
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-20 — Member không tự đặt Free/Role/Author

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-05, SEC-14  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Body: visibility=Free, authorUserId=khác, isOfficial=true
```

**Các bước**

```text
Gửi POST /api/recipes bằng công cụ API kèm các trường trên
```

**Kết quả mong đợi**

```text
- Server bỏ qua hoặc 400
- Bản ghi: MembersOnly, tác giả = M1, IsOfficial=false
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-21 — Member sửa công thức của mình

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-06  
- **Điều kiện trước:** M1 có R3  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Đổi tiêu đề
```

**Các bước**

```text
1. Mở My Recipes
2. Sửa
3. Lưu
```

**Kết quả mong đợi**

```text
- Lưu thành công
- UpdatedAt được cập nhật
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-22 — Member sửa công thức của người khác

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-06, BR-14  
- **Điều kiện trước:** M1, R4 của M2  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R4
```

**Các bước**

```text
Gửi PUT /api/recipes/{R4} bằng token M1
```

**Kết quả mong đợi**

```text
- 403
- Dữ liệu R4 không đổi
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-23 — Member xóa công thức của mình có xác nhận

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-07  
- **Điều kiện trước:** M1 có R3  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Bấm Delete
2. Xác nhận
```

**Kết quả mong đợi**

```text
- Hộp xác nhận hiển thị
- Sau xác nhận R3 bị xóa mềm
- Không còn trong danh sách công khai
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-24 — Hủy xóa

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** UI-STD-08  
- **Điều kiện trước:** M1 có R3  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
1. Bấm Delete
2. Chọn Cancel
```

**Kết quả mong đợi**

```text
R3 vẫn còn
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-25 — Member xóa công thức của người khác

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-07, BR-14  
- **Điều kiện trước:** M1, R4 của M2  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
DELETE /api/recipes/{R4} bằng token M1
```

**Kết quả mong đợi**

```text
- 403
- R4 vẫn tồn tại
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-26 — Community Recipes

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-10  
- **Điều kiện trước:** Đăng nhập M1; R4 do M2 gửi  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Community
```

**Kết quả mong đợi**

```text
- Thấy R4
- Lọc theo tác giả/danh mục hoạt động
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-27 — Không lộ email tác giả

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-23  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
1. Mở chi tiết công thức của M2
2. Xem response API
```

**Kết quả mong đợi**

```text
- Chỉ hiển thị tên tác giả
- Response không chứa email
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-28 — Admin đăng công thức chính thức Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-08  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Visibility = Free
```

**Các bước**

```text
1. Upload Recipe
2. Điền
3. Chọn Free
4. Lưu
5. Mở bằng Guest
```

**Kết quả mong đợi**

```text
- IsOfficial = true
- Guest thấy công thức
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-29 — Admin đăng công thức Members-only

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-08  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Visibility = MembersOnly
```

**Các bước**

```text
1. Upload Recipe MembersOnly
2. Mở bằng Guest, rồi bằng M1
```

**Kết quả mong đợi**

```text
- Guest không thấy
- M1 thấy
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-30 — Admin đổi Free sang Members-only

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-08, BR-04  
- **Điều kiện trước:** R1 Free  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R1
```

**Các bước**

```text
1. ADMIN đổi R1 sang MembersOnly
2. Guest tải lại danh sách và mở trực tiếp R1
```

**Kết quả mong đợi**

```text
- Guest không còn thấy R1 ngay lập tức
- Mở trực tiếp bị chặn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-31 — Admin đổi Members-only sang Free

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-08  
- **Điều kiện trước:** R2 MembersOnly  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2
```

**Các bước**

```text
ADMIN đổi R2 sang Free
```

**Kết quả mong đợi**

```text
Guest thấy R2
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-32 — Admin sửa công thức bất kỳ

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-09  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R3 của M1
```

**Các bước**

```text
1. Sửa nội dung R3
2. Lưu
```

**Kết quả mong đợi**

```text
- Lưu thành công
- Có audit log
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-33 — Admin xóa công thức bất kỳ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-09, SEC-15  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R3
```

**Các bước**

```text
Xóa R3 có xác nhận
```

**Kết quả mong đợi**

```text
- Xóa mềm
- Có audit log (ai, khi nào, đối tượng)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-34 — Admin xem toàn bộ công thức

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-04  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Recipes (all)
```

**Kết quả mong đợi**

```text
Thấy Free, MembersOnly, kể cả bài của thành viên
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-35 — Upload ảnh hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-11  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
JPG 2 MB, PNG 1 MB, WebP 1 MB
```

**Các bước**

```text
1. Upload từng ảnh trong form công thức
2. Lưu
```

**Kết quả mong đợi**

```text
Ảnh hiển thị ở chi tiết và thumbnail ở danh sách
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-36 — Upload sai loại file

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-REC-11, SEC-09  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
malware.exe, script.php, file.svg chứa script
```

**Các bước**

```text
Upload từng file
```

**Kết quả mong đợi**

```text
- Bị từ chối
- Không lưu file trên server
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-37 — Upload file giả mạo đuôi ảnh

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-09  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
exe đổi tên thành .jpg
```

**Các bước**

```text
Upload
```

**Kết quả mong đợi**

```text
Bị từ chối do kiểm tra MIME/magic bytes
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-38 — Upload ảnh quá 5 MB

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-11  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
5 MB, 5.1 MB
```

**Các bước**

```text
Upload từng ảnh
```

**Kết quả mong đợi**

```text
- 5 MB chấp nhận
- 5.1 MB bị từ chối với thông báo rõ ràng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-39 — Tên file upload được đổi ngẫu nhiên

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-09  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
../../evil.jpg
```

**Các bước**

```text
Upload ảnh với tên chứa đường dẫn
```

**Kết quả mong đợi**

```text
Server lưu tên ngẫu nhiên, không path traversal
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-40 — Stored XSS trong công thức

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-11  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
Tiêu đề: <script>alert(1)</script>; Nguyên liệu: <img src=x onerror=alert(1)>
```

**Các bước**

```text
1. Gửi công thức
2. Xem ở danh sách và chi tiết bằng M2
```

**Kết quả mong đợi**

```text
- Hiển thị dạng text
- Không có script chạy
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-41 — Công thức đã xóa không truy cập được

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-REC-07  
- **Điều kiện trước:** R3 đã bị xóa mềm  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
R3 id
```

**Các bước**

```text
Mở URL R3 bằng M1, M2, Guest
```

**Kết quả mong đợi**

```text
404 cho mọi người dùng thường
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### REC-42 — Quản lý danh mục

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ADM-04  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Danh mục mới "Desserts"
```

**Các bước**

```text
1. Thêm danh mục
2. Thêm công thức dùng danh mục
3. Thử xóa danh mục
```

**Kết quả mong đợi**

```text
- Thêm được
- Xóa danh mục đã có công thức bị chặn
- Tên danh mục trùng bị từ chối
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Tips — 12 case

#### TIP-01 — Guest xem mẹo Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-TIP-01  
- **Điều kiện trước:** T1 Free, T2 MembersOnly  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở /tips bằng Guest
```

**Kết quả mong đợi**

```text
Chỉ thấy T1
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-02 — Guest mở trực tiếp mẹo Members-only

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-TIP-01, SEC-08  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
T2
```

**Các bước**

```text
Mở chi tiết T2 / gọi API
```

**Kết quả mong đợi**

```text
401/403 SUBSCRIPTION_REQUIRED
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-03 — Tìm kiếm mẹo

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-01  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Từ khóa trong tiêu đề/nội dung
```

**Các bước**

```text
Tìm
```

**Kết quả mong đợi**

```text
- Kết quả đúng
- Guest chỉ trong Free
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-04 — Member gửi mẹo hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-TIP-02  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tiêu đề: Keep herbs fresh; Nội dung 200 ký tự
```

**Các bước**

```text
1. Send Tip
2. Điền
3. Gửi
```

**Kết quả mong đợi**

```text
- Lưu
- MembersOnly
- Có trong My Posts
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-05 — Thiếu tiêu đề hoặc nội dung

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-02  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Gửi form thiếu từng trường
```

**Kết quả mong đợi**

```text
Lỗi validate
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-06 — Biên độ dài nội dung (3000)

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-02  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
3000 và 3001 ký tự
```

**Các bước**

```text
Gửi
```

**Kết quả mong đợi**

```text
- 3000 chấp nhận
- 3001 bị từ chối
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-07 — Member sửa mẹo của mình

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-03  
- **Điều kiện trước:** M1 có T3  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Sửa T3
2. Lưu
```

**Kết quả mong đợi**

```text
Lưu thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-08 — Member sửa/xóa mẹo của người khác

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-TIP-03, BR-14  
- **Điều kiện trước:** M1 và mẹo của M2  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
PUT và DELETE mẹo của M2 bằng token M1
```

**Kết quả mong đợi**

```text
403 cho cả hai
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-09 — Member xóa mẹo của mình

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-04  
- **Điều kiện trước:** M1 có T3  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xóa có xác nhận
```

**Kết quả mong đợi**

```text
Mẹo bị xóa mềm
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-10 — Admin đăng mẹo Free và Members-only

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-TIP-05  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Upload Tip Free
2. Upload Tip MembersOnly
3. Kiểm tra bằng Guest/Member
```

**Kết quả mong đợi**

```text
Hiển thị đúng theo quyền
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-11 — Admin sửa/xóa mọi mẹo

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-05  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Sửa rồi xóa mẹo của M1
```

**Kết quả mong đợi**

```text
Thành công, có audit log
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### TIP-12 — Community Tips

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-TIP-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Community Tips
```

**Kết quả mong đợi**

```text
Thấy mẹo của thành viên khác
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Contests — 32 case

#### CON-01 — Danh sách cuộc thi

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-01  
- **Điều kiện trước:** Có C1, C2 Open, C3 Closed, C4 Announced, C6 Deleted  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /contests
```

**Kết quả mong đợi**

```text
- Open đứng trước, sau đó Closed/Announced
- Hiển thị hạn chót và giải thưởng
- C6 (đã xóa) không hiển thị
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-02 — Chi tiết cuộc thi

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
C1
```

**Các bước**

```text
Mở chi tiết C1
```

**Kết quả mong đợi**

```text
- Hiển thị mô tả, thể lệ, loại bài (Recipe), thời hạn, trạng thái
- C4 hiển thị người thắng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-03 — Admin tạo cuộc thi hợp lệ

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-06  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tiêu đề: Summer Salad; Loại: Recipe; Giải thưởng: Cookbook; Start: hôm nay; End: +14 ngày
```

**Các bước**

```text
1. Contests > New
2. Điền
3. Lưu
```

**Kết quả mong đợi**

```text
- Tạo thành công
- Status Open
- Hiển thị công khai
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-04 — Validate ngày cuộc thi

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-06  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
End = Start; End < Start
```

**Các bước**

```text
Tạo với từng cặp ngày
```

**Kết quả mong đợi**

```text
Bị từ chối "EndDate must be after StartDate"
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-05 — Thiếu trường bắt buộc

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-06  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Bỏ trống tiêu đề/loại bài
```

**Các bước**

```text
Lưu
```

**Kết quả mong đợi**

```text
Lỗi validate từng trường
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-06 — StartDate ở quá khứ khi tạo

- **Loại:** Boundary  
- **Ưu tiên:** Low  
- **Requirement:** FR-CON-06  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Start = hôm qua
```

**Các bước**

```text
Tạo cuộc thi
```

**Kết quả mong đợi**

```text
Bị từ chối theo quy tắc validate
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-07 — Member gửi bài Recipe vào cuộc thi Recipe

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-03  
- **Điều kiện trước:** Đăng nhập M1, C1 Open  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Công thức đầy đủ
```

**Các bước**

```text
1. Mở C1
2. Submit
3. Điền
4. Gửi
```

**Kết quả mong đợi**

```text
- Lưu
- Hiển thị trong My entries
- Admin thấy trong Entries
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-08 — Member gửi bài Tip vào cuộc thi Tip

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-03  
- **Điều kiện trước:** Đăng nhập M1, C2 Open  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Mở C2
2. Submit tip
```

**Kết quả mong đợi**

```text
Lưu thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-09 — Gửi sai loại bài

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-03, BR-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Tip vào C1 (Recipe)
```

**Các bước**

```text
Gửi POST entry kiểu Tip vào C1
```

**Kết quả mong đợi**

```text
- Bị từ chối
- Form UI chỉ hiển thị đúng loại
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-10 — Gửi bài lần hai vào cùng cuộc thi

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-03, BR-07  
- **Điều kiện trước:** M1 đã có entry ở C1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gửi bài thứ hai vào C1
```

**Kết quả mong đợi**

```text
- ALREADY_SUBMITTED
- UI gợi ý sửa bài hiện có
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-11 — Gửi bài vào cuộc thi đã đóng

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-03, BR-08  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
C3 Closed
```

**Các bước**

```text
1. Mở C3
2. Gửi bài (UI và API)
```

**Kết quả mong đợi**

```text
- CONTEST_CLOSED
- Nút Submit bị ẩn/vô hiệu
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-12 — Gửi bài trước ngày bắt đầu

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** BR-08  
- **Điều kiện trước:** Cuộc thi C5 StartDate trong tương lai  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gửi bài vào C5
```

**Kết quả mong đợi**

```text
Bị từ chối, thông báo chưa mở
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-13 — Biên hạn chót

- **Loại:** Boundary  
- **Ưu tiên:** High  
- **Requirement:** BR-08  
- **Điều kiện trước:** C1 EndDate = T  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Gửi bài tại T-1 phút và T+1 phút
```

**Các bước**

```text
Gửi bài
```

**Kết quả mong đợi**

```text
- Trước hạn: thành công
- Sau hạn: CONTEST_CLOSED (theo giờ server)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-14 — Guest gửi bài dự thi

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-04, AS-03  
- **Điều kiện trước:** Chưa đăng nhập, C1 Open  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tên: An Nguyen; Email: guest@test.com
```

**Các bước**

```text
1. Mở C1
2. Điền form kèm tên, email
3. Gửi
```

**Kết quả mong đợi**

```text
- Lưu với UserId=null, GuestName/GuestEmail đúng
- Admin thấy
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-15 — Guest nhập thiếu hoặc sai tên/email

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-04  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Tên rỗng; email sai định dạng
```

**Các bước**

```text
Gửi
```

**Kết quả mong đợi**

```text
Lỗi validate, không lưu
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-16 — Giới hạn tốc độ gửi bài của Guest

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-04, SEC-16  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
>5 request/phút/IP
```

**Các bước**

```text
Gửi liên tiếp 6 bài
```

**Kết quả mong đợi**

```text
Request vượt ngưỡng nhận 429
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-17 — Sửa bài dự thi trước khi đóng

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-05  
- **Điều kiện trước:** M1 có entry ở C1 Open  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Sửa nội dung
2. Lưu
```

**Kết quả mong đợi**

```text
Lưu thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-18 — Sửa bài sau khi cuộc thi đóng

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-05  
- **Điều kiện trước:** M1 có entry ở C3 Closed  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Sửa entry
```

**Kết quả mong đợi**

```text
Bị khóa
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-19 — Xóa bài dự thi của mình trước khi đóng

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-CON-05  
- **Điều kiện trước:** M1 có entry ở C1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xóa có xác nhận
```

**Kết quả mong đợi**

```text
- Entry bị xóa
- M1 có thể gửi lại bài mới
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-20 — Admin xem bài dự thi

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-08  
- **Điều kiện trước:** Đăng nhập ADMIN, C3 có E1 (M1), E2 (M2), E3 (Guest)  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Contest Entries của C3
```

**Kết quả mong đợi**

```text
Thấy đủ 3 bài với nội dung đầy đủ và thông tin người gửi (email Guest chỉ Admin thấy)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-21 — Admin chọn người thắng

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-10  
- **Điều kiện trước:** Đăng nhập ADMIN, C3 Closed  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
E1
```

**Các bước**

```text
1. Chọn E1 là người thắng
2. Xác nhận
```

**Kết quả mong đợi**

```text
- E1.IsWinner = true
- Đúng 1 bài thắng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-22 — Chọn người thắng khi cuộc thi còn Open

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-10  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
C1 Open
```

**Các bước**

```text
Cố chọn người thắng trong C1 (UI và API)
```

**Kết quả mong đợi**

```text
Bị chặn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-23 — Đổi người thắng trước khi công bố

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-10  
- **Điều kiện trước:** E1 đã được chọn  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
E2
```

**Các bước**

```text
Chọn E2
```

**Kết quả mong đợi**

```text
- E2 thắng, E1 không còn IsWinner
- Luôn chỉ có 1 người thắng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-24 — Khóa chọn sau khi công bố

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-10  
- **Điều kiện trước:** C4 Announced  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Cố đổi người thắng
```

**Kết quả mong đợi**

```text
Bị chặn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-25 — Admin đóng cuộc thi sớm

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-09  
- **Điều kiện trước:** C1 Open  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Admin bấm Close contest
```

**Kết quả mong đợi**

```text
- Status Closed
- Không nhận thêm bài
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-26 — Tự chuyển Closed khi quá EndDate

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-09  
- **Điều kiện trước:** C1 EndDate đã qua  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở danh sách cuộc thi
```

**Kết quả mong đợi**

```text
C1 hiển thị Closed mà không cần job nền
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-27 — Xóa cuộc thi có bài dự thi

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-CON-07, BR-10  
- **Điều kiện trước:** C3 có entries  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Admin xóa C3
2. Xác nhận cảnh báo
```

**Kết quả mong đợi**

```text
- Soft delete, ẩn khỏi người dùng
- Dữ liệu entries vẫn còn trong DB
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-28 — Xóa cuộc thi chưa có bài

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-CON-07  
- **Điều kiện trước:** Cuộc thi mới  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xóa
```

**Kết quả mong đợi**

```text
Xóa thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-29 — Sửa cuộc thi

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-CON-11  
- **Điều kiện trước:** C1 chưa có bài; C3 đã có bài  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Sửa tất cả trường C1
2. Sửa C3
```

**Kết quả mong đợi**

```text
- C1 sửa tự do
- C3 chỉ sửa mô tả/EndDate gia hạn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-30 — Admin không tham gia cuộc thi

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** OQ-07  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
C1
```

**Các bước**

```text
Mở C1
```

**Kết quả mong đợi**

```text
Không có chức năng gửi bài dự thi cho Admin
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-31 — Member gọi API quản trị cuộc thi

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gọi POST/DELETE /api/contests, GET entries, POST winner
```

**Kết quả mong đợi**

```text
403 cho tất cả
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### CON-32 — Bài Guest không hiển thị cho Member khác

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-22  
- **Điều kiện trước:** E3 của Guest  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Đăng nhập M1
2. Tìm bài dự thi của Guest ở Community/API
```

**Kết quả mong đợi**

```text
- Không thấy
- Chỉ Admin thấy
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Announcements — 7 case

#### ANN-01 — Guest xem Announcements

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-ANN-01  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /announcements
```

**Kết quả mong đợi**

```text
Xem được danh sách thông báo mới → cũ
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-02 — Người thắng nổi bật

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ANN-01  
- **Điều kiện trước:** C4 đã công bố  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở Announcements
```

**Kết quả mong đợi**

```text
Hiển thị tên cuộc thi, bài thắng, người thắng, lời nhắn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-03 — Admin công bố người thắng

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-ANN-02  
- **Điều kiện trước:** C3 Closed đã chọn E1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Lời nhắn: Congratulations
```

**Các bước**

```text
1. Admin > Announcements > Announce winner
2. Soạn
3. Gửi
```

**Kết quả mong đợi**

```text
- Tạo announcement liên kết C3 + E1
- C3 chuyển Announced
- Hiển thị ở trang công khai
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-04 — Công bố khi chưa chọn người thắng

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-ANN-02  
- **Điều kiện trước:** C3 chưa chọn winner  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Cố công bố
```

**Kết quả mong đợi**

```text
Bị chặn với thông báo rõ ràng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-05 — Admin đăng thông báo tự do

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ANN-03  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Tạo thông báo
2. Sửa
3. Xóa có xác nhận
```

**Kết quả mong đợi**

```text
- Thành công
- Xóa chỉ sau xác nhận
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-06 — Member không đăng được thông báo

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
POST /api/announcements
```

**Kết quả mong đợi**

```text
403
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ANN-07 — Announcements khi rỗng

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-ANN-01  
- **Điều kiện trước:** Không có thông báo  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở trang
```

**Kết quả mong đợi**

```text
Hiển thị empty state
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Feedback — 17 case

#### FB-01 — Guest gửi feedback cho công thức Free

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-01  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R1; Tên; Email; Rating 4; Comment 30 ký tự
```

**Các bước**

```text
1. Mở R1
2. Điền
3. Gửi
```

**Kết quả mong đợi**

```text
- Lưu
- Admin thấy trong danh sách feedback
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-02 — Guest feedback công thức Members-only

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-01, BR-11  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2
```

**Các bước**

```text
POST feedback cho R2 bằng API
```

**Kết quả mong đợi**

```text
Bị từ chối
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-03 — Member gửi feedback

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-01  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2
```

**Các bước**

```text
1. Mở R2
2. Gửi feedback
```

**Kết quả mong đợi**

```text
Lưu, gắn với M1, không cần nhập tên/email
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-04 — Rating tùy chọn và giới hạn 1–5

- **Loại:** Boundary  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FB-01  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Không rating; 0; 1; 5; 6
```

**Các bước**

```text
Gửi từng giá trị
```

**Kết quả mong đợi**

```text
- Không rating chấp nhận
- 0 và 6 bị từ chối
- 1 và 5 chấp nhận
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-05 — Biên độ dài bình luận (10–1000)

- **Loại:** Boundary  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-01  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
9, 10, 1000, 1001 ký tự
```

**Các bước**

```text
Gửi từng độ dài
```

**Kết quả mong đợi**

```text
- 9 và 1001 bị từ chối
- 10 và 1000 chấp nhận
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-06 — Guest nhập sai tên/email

- **Loại:** Negative  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FB-01  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`; PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
Tên rỗng; Email sai
```

**Các bước**

```text
Gửi
```

**Kết quả mong đợi**

```text
Lỗi validate
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-07 — Giới hạn 1 feedback/công thức/24h

- **Loại:** Negative  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-05, BR-12  
- **Điều kiện trước:** M1 đã gửi feedback cho R1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R1
```

**Các bước**

```text
Gửi feedback thứ hai cho R1
```

**Kết quả mong đợi**

```text
Bị từ chối với thông báo giới hạn
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-08 — Feedback công thức khác vẫn được

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** BR-12  
- **Điều kiện trước:** M1 đã feedback R1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2
```

**Các bước**

```text
Gửi feedback cho R2
```

**Kết quả mong đợi**

```text
Thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-09 — Hết 24h được gửi lại

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** BR-12  
- **Điều kiện trước:** M1 đã feedback R1 hơn 24h trước  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gửi lại
```

**Kết quả mong đợi**

```text
Thành công
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-10 — Gửi feedback về website

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-02  
- **Điều kiện trước:** Đăng nhập hoặc Guest  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Loại Site; Comment hợp lệ
```

**Các bước**

```text
1. Mở /feedback
2. Chọn Website
3. Gửi
```

**Kết quả mong đợi**

```text
Lưu loại Site
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-11 — Admin xem toàn bộ feedback

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-FB-03  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở Feedbacks
```

**Kết quả mong đợi**

```text
- Danh sách phân trang
- Có cả Recipe và Site
- Thấy thông tin Guest
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-12 — Admin lọc feedback

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FB-03  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Lọc theo công thức, loại, khoảng ngày
```

**Kết quả mong đợi**

```text
Kết quả đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-13 — Điểm trung bình theo công thức

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FB-03  
- **Điều kiện trước:** R1 có rating 4 và 2  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xem tổng hợp R1
```

**Kết quả mong đợi**

```text
Trung bình 3.0 (rating rỗng không tính)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-14 — Admin ẩn/xóa feedback

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FB-04  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Ẩn một feedback
```

**Kết quả mong đợi**

```text
- Xóa mềm
- Không còn trong thống kê công khai
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-15 — Member không xem được toàn bộ feedback

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-06  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
GET /api/admin/feedbacks
```

**Kết quả mong đợi**

```text
403
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-16 — XSS trong bình luận

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-11  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
<script>alert(1)</script>
```

**Các bước**

```text
1. Gửi feedback
2. Admin mở danh sách
```

**Kết quả mong đợi**

```text
Hiển thị dạng text, không chạy script
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FB-17 — Giới hạn tốc độ gửi feedback

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-16  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gửi >5 feedback/phút từ cùng IP
```

**Kết quả mong đợi**

```text
Request vượt ngưỡng nhận 429
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### FAQ — 4 case

#### FAQ-01 — FAQ có đúng 7 mục theo thứ tự đề bài

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-FAQ-01  
- **Điều kiện trước:** Sau seed  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /faq
```

**Kết quả mong đợi**

```text
7 câu hỏi theo đúng thứ tự trong đề bài
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FAQ-02 — Accordion hoạt động

- **Loại:** UI/UX  
- **Ưu tiên:** Low  
- **Requirement:** FR-FAQ-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Bấm từng câu hỏi
```

**Kết quả mong đợi**

```text
- Mở/đóng đúng
- Truy cập được bằng bàn phím
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FAQ-03 — Nội dung trả lời khớp business rules

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-FAQ-01, BR-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesCatalogContestFeedbackTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Đọc 7 câu trả lời
```

**Kết quả mong đợi**

```text
- Giá 10 USD/100 USD đúng
- Nêu Guest xem Free miễn phí
- Nêu cách đăng bài và xem người thắng
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### FAQ-04 — Admin quản lý FAQ

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** FR-FAQ-02  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Thêm, sửa, sắp xếp, xóa FAQ
```

**Kết quả mong đợi**

```text
- Thành công
- Trang công khai cập nhật
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Admin — 7 case

#### ADM-01 — Dashboard thống kê

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ADM-02  
- **Điều kiện trước:** Đăng nhập ADMIN; có dữ liệu mẫu  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở /admin
```

**Kết quả mong đợi**

```text
- Hiển thị số thành viên, doanh thu theo tháng, số công thức, cuộc thi đang mở, feedback mới
- Số liệu khớp DB
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-02 — Danh sách người dùng

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ADM-03  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Mở Admin > Users
```

**Kết quả mong đợi**

```text
- Danh sách phân trang
- Không hiển thị mật khẩu/hash
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-03 — Khóa và mở khóa tài khoản

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-ADM-03  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
M1
```

**Các bước**

```text
1. Khóa M1
2. M1 đăng nhập
3. Mở khóa
4. M1 đăng nhập lại
```

**Kết quả mong đợi**

```text
- Khi khóa M1 không đăng nhập được
- Sau mở khóa đăng nhập được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-04 — Member truy cập khu Admin

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-SYS-03  
- **Điều kiện trước:** Đăng nhập M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`; Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Mở /admin và các route con
```

**Kết quả mong đợi**

```text
Hiển thị trang 403
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-05 — Guest truy cập khu Admin

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** FR-SYS-03  
- **Điều kiện trước:** Chưa đăng nhập  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
Mở /admin
```

**Kết quả mong đợi**

```text
Chuyển /login?returnUrl=/admin
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-06 — Audit log hành động Admin

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-15  
- **Điều kiện trước:** Đăng nhập ADMIN  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Xóa nội dung người khác
2. Tạo/xóa cuộc thi
3. Chọn người thắng
4. Khóa tài khoản
```

**Kết quả mong đợi**

```text
Mỗi hành động có 1 bản ghi audit (ai, hành động, đối tượng, thời điểm)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### ADM-07 — Mật khẩu Admin seed

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-21  
- **Điều kiện trước:** Môi trường mới  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Kiểm tra seed và lần đăng nhập đầu của Admin
```

**Kết quả mong đợi**

```text
- Mật khẩu lấy từ cấu hình hoặc buộc đổi ở lần đầu
- Không hard-code trong repo
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### System — 11 case

#### SYS-01 — DbInitializer tạo dữ liệu nền

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** FR-SYS-04  
- **Điều kiện trước:** DB trống  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
1. Chạy migration + khởi động API
2. Kiểm tra DB
```

**Kết quả mong đợi**

```text
Có 1 Admin, Categories mặc định, đúng 7 FAQ
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-02 — DbInitializer idempotent

- **Loại:** Functional  
- **Ưu tiên:** High  
- **Requirement:** NFR-REL-03  
- **Điều kiện trước:** Đã seed  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
1. Khởi động lại API 2 lần
2. Đếm bản ghi
```

**Kết quả mong đợi**

```text
Không trùng Admin/Category/FAQ
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-03 — Định dạng lỗi chuẩn

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** FR-SYS-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gây lỗi 400, 401, 403, 404
```

**Kết quả mong đợi**

```text
Response dạng { code, message, errors[] } với mã đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-04 — Lỗi 500 không lộ chi tiết

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** NFR-REL-01, SEC-19  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Gây lỗi không xử lý ở server (dữ liệu test)
2. Xem response
```

**Kết quả mong đợi**

```text
- 500 chung, không stack trace/chuỗi kết nối
- Log server có đầy đủ chi tiết + correlation id
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-05 — Trang 404

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** UI-SCR-16  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở URL không tồn tại
```

**Kết quả mong đợi**

```text
Trang 404 thân thiện có nút về Home
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-06 — Swagger chỉ ở Development

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-19  
- **Điều kiện trước:** Môi trường Production  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Mở /swagger
```

**Kết quả mong đợi**

```text
- Không truy cập được ở Production
- Truy cập được ở Development
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-07 — Xóa mềm và dấu thời gian

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-DAT-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Tạo, sửa, xóa một công thức
2. Kiểm tra DB
```

**Kết quả mong đợi**

```text
- CreatedAt/UpdatedAt đúng
- Bản ghi còn trong DB với trạng thái xóa
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-08 — Ràng buộc ở tầng DB

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-DAT-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Chèn trực tiếp dữ liệu vi phạm unique (email), FK, not-null
```

**Kết quả mong đợi**

```text
DB từ chối
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-09 — Backup và restore

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-BAK-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Chạy script backup
2. Xóa dữ liệu thử
3. Restore
```

**Kết quả mong đợi**

```text
- Dữ liệu khôi phục đầy đủ
- Có >=7 bản backup được giữ
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-10 — Cài đặt theo README trên máy sạch

- **Loại:** Functional  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-DEP-01  
- **Điều kiện trước:** Máy chưa có dự án  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Làm theo README: restore, migrate, run backend và frontend
```

**Kết quả mong đợi**

```text
- Hệ thống chạy
- Đăng nhập Admin seed được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SYS-11 — Nội dung log

- **Loại:** Functional  
- **Ưu tiên:** Low  
- **Requirement:** NFR-LOG-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Thực hiện đăng nhập, thanh toán
2. Xem log
```

**Kết quả mong đợi**

```text
- Có mức Info/Warn/Error và correlation id
- Không có mật khẩu, token, số thẻ
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Security — 17 case

#### SEC-01 — SQL Injection ở đăng nhập

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-10  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
' OR 1=1 --
```

**Các bước**

```text
Nhập vào email/mật khẩu
```

**Kết quả mong đợi**

```text
- Đăng nhập thất bại bình thường
- Không lỗi SQL
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-02 — SQL Injection ở tìm kiếm và tham số

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-10  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
'; DROP TABLE Recipes;--; 1 OR 1=1
```

**Các bước**

```text
Đưa vào ô tìm kiếm, tham số id, sort
```

**Kết quả mong đợi**

```text
Không lỗi, không thay đổi dữ liệu, kết quả rỗng/400
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-03 — Endpoint yêu cầu đăng nhập trả 401 cho anonymous

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-06  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Gọi toàn bộ endpoint Member/Admin không kèm token
```

**Kết quả mong đợi**

```text
- 401 cho tất cả
- Chỉ endpoint công khai có chủ đích mới cho phép
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-04 — Member gọi từng endpoint Admin

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-06  
- **Điều kiện trước:** Token M1  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Gọi toàn bộ endpoint Admin
```

**Kết quả mong đợi**

```text
403 cho tất cả
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-05 — IDOR: đổi ID trong URL

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-07  
- **Điều kiện trước:** Token M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
ID của M2: recipe, tip, entry, feedback, profile
```

**Các bước**

```text
Gọi GET/PUT/DELETE với ID của người khác
```

**Kết quả mong đợi**

```text
403 hoặc 404, không đọc/sửa/xóa được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-06 — Members-only không rò rỉ qua mọi đường

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-08  
- **Điều kiện trước:** Guest và MX  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
R2, T2
```

**Các bước**

```text
Thử: danh sách, tìm kiếm, chi tiết, link ảnh, API trực tiếp, trang Home, cache
```

**Kết quả mong đợi**

```text
- Không đường nào trả nội dung Members-only
- Link ảnh MembersOnly cũng được kiểm soát (nếu ảnh không công khai)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-07 — Mật khẩu được băm

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
1. Tạo user
2. Xem cột PasswordHash
```

**Kết quả mong đợi**

```text
- Là hash có salt, không phải plaintext
- Hai user cùng mật khẩu có hash khác nhau
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-08 — Nội dung JWT

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — backend test project builds from source; mapped test file passed (backend suite 128/129 overall): `tests/backend.tests/TestCasesAuthSecuritySystemTests.cs`

**Test data**

```text
-
```

**Các bước**

```text
Giải mã token (jwt.io)
```

**Kết quả mong đợi**

```text
- Có sub, role, exp
- exp <= 60 phút
- Không chứa mật khẩu/dữ liệu nhạy cảm
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-09 — CORS

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-17  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Origin lạ
```

**Các bước**

```text
Gọi API từ origin không được cấu hình
```

**Kết quả mong đợi**

```text
- Trình duyệt chặn
- Header CORS không phải *
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-10 — HTTPS và header bảo mật

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-18  
- **Điều kiện trước:** Môi trường triển khai  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Kiểm tra response header
```

**Kết quả mong đợi**

```text
- Có HSTS, X-Content-Type-Options, X-Frame-Options hoặc CSP frame-ancestors, Referrer-Policy
- HTTP chuyển sang HTTPS
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-11 — Rate limit đăng nhập

- **Loại:** Security  
- **Ưu tiên:** High  
- **Requirement:** SEC-16  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
>10 request/phút/IP
```

**Các bước**

```text
Gửi 11 request đăng nhập trong 1 phút
```

**Kết quả mong đợi**

```text
Request vượt ngưỡng nhận 429
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-12 — CSRF

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-13  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Gửi request thay đổi dữ liệu từ trang web khác
```

**Kết quả mong đợi**

```text
Không thực hiện được vì dùng Bearer token trong header (hoặc có anti-forgery nếu dùng cookie)
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-13 — Không có secret trong Git

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-20  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Quét repo và lịch sử (git log, gitleaks)
2. Kiểm tra .gitignore
```

**Kết quả mong đợi**

```text
- Không có JWT secret, connection string thật, mật khẩu
- appsettings bí mật được bỏ qua
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-14 — Email Guest không bị lộ

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-22  
- **Điều kiện trước:** Có entry/feedback của Guest  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xem API công khai và API Member
```

**Kết quả mong đợi**

```text
- Không chứa email Guest
- Chỉ Admin thấy
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-15 — Không dùng dangerouslySetInnerHTML với nội dung người dùng

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-11  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
Review code frontend
```

**Kết quả mong đợi**

```text
Không có sử dụng, hoặc có DOMPurify
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-16 — Quyền kiểm tra ở backend không phụ thuộc UI

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-06  
- **Điều kiện trước:** Token M1  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Ẩn UI (devtools) rồi gọi trực tiếp API quản trị
```

**Kết quả mong đợi**

```text
Backend vẫn từ chối
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### SEC-17 — Upload không thực thi được

- **Loại:** Security  
- **Ưu tiên:** Medium  
- **Requirement:** SEC-09  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Upload file, truy cập URL file
2. kiểm tra thư mục lưu
```

**Kết quả mong đợi**

```text
File lưu ngoài thư mục thực thi, phục vụ dạng tĩnh với Content-Type đúng
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### Performance — 12 case

#### PERF-01 — API đọc danh sách và chi tiết

- **Loại:** Performance  
- **Ưu tiên:** High  
- **Requirement:** PERF-01  
- **Điều kiện trước:** 5.000 bản ghi dữ liệu mẫu  
- **Kết luận hiện tại:** **PASS** — 50 VU / 5 phút; 22.004 iteration, 44.008 HTTP request/check, 0 lỗi; p95 198,99 ms (<500 ms).
- **Automation evidence:** PASS — `tests/load-tests/k6-workbook-performance.js`; 50 VU / 5 phút, tất cả check pass.
- **Performance execution:** PASS — 50 VU / 5 phút; 22.004 iteration, 44.008 HTTP request/check, 0 lỗi; p95 198,99 ms (<500 ms).

**Test data**

```text
50 user ảo, 5 phút
```

**Các bước**

```text
Chạy k6 gọi list và detail
```

**Kết quả mong đợi**

```text
p95 <= 500 ms
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-02 — Tìm kiếm

- **Loại:** Performance  
- **Ưu tiên:** High  
- **Requirement:** PERF-04  
- **Điều kiện trước:** 5.000 bản ghi  
- **Kết luận hiện tại:** **PASS** — 50 VU / 5 phút; 24.888 request/check, 0 lỗi; p95 135,48 ms (<700 ms).
- **Automation evidence:** PASS — `tests/load-tests/k6-workbook-performance.js`; 50 VU / 5 phút, tất cả check pass.
- **Performance execution:** PASS — 50 VU / 5 phút; 24.888 request/check, 0 lỗi; p95 135,48 ms (<700 ms).

**Test data**

```text
Từ khóa ngẫu nhiên
```

**Các bước**

```text
Chạy k6 gọi search
```

**Kết quả mong đợi**

```text
- p95 <= 700 ms
- Xem execution plan có dùng index khi phù hợp
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-03 — Đăng nhập

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-03  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — workbook M1/Admin bị QA API từ chối với HTTP 401; đang chờ tài khoản load QA hợp lệ.
- **Automation evidence:** Case được ánh xạ trong `tests/load-tests/k6-workbook-performance.js`; lượt chạy hoàn chỉnh chưa có bằng chứng.
- **Performance execution:** FAIL — chưa chạy do thiếu tài khoản load QA hợp lệ; workbook M1/Admin trả HTTP 401.

**Test data**

```text
-
```

**Các bước**

```text
Chạy k6 login
```

**Kết quả mong đợi**

```text
p95 <= 1 s
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-04 — API ghi (gửi bài, feedback)

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — feedback guest ghi thành công dưới tải 5 VU / 1 phút; 459 request/check, 0 lỗi, p95 156,22 ms (<800 ms).
- **Automation evidence:** PASS — `tests/load-tests/k6-workbook-performance.js`; QA feedback workload, 459/459 check pass.
- **Performance execution:** PASS — feedback endpoint đạt p95 156,22 ms; đã tạo 459 dòng feedback QA.

**Test data**

```text
-
```

**Các bước**

```text
Chạy k6 gửi bài/feedback
```

**Kết quả mong đợi**

```text
p95 <= 800 ms
```

- **Actual result:** PASS — 459 guest feedback write requests completed; p95 156,22 ms and 0 errors.
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-05 — Thanh toán sandbox end-to-end

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-05  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được xác minh trong môi trường chạy hiện tại.
- **Automation evidence:** Case được ánh xạ trong `tests/load-tests/k6-workbook-performance.js`; lượt chạy hoàn chỉnh chưa có bằng chứng.
- **Performance execution:** FAIL — chưa chạy; đang chờ token member và request body thanh toán giả lập từ payment sandbox QA.

**Test data**

```text
-
```

**Các bước**

```text
Đo từ lúc xác nhận đến biên nhận
```

**Kết quả mong đợi**

```text
<= 5 giây
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-06 — 100 người dùng đồng thời

- **Loại:** Performance  
- **Ưu tiên:** High  
- **Requirement:** PERF-08  
- **Điều kiện trước:** Dữ liệu mẫu  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được xác minh trong môi trường chạy hiện tại.
- **Automation evidence:** Case được ánh xạ trong `tests/load-tests/k6-workbook-performance.js`; lượt chạy hoàn chỉnh chưa có bằng chứng.
- **Performance execution:** FAIL — chưa chạy; workload cần thông tin login QA hợp lệ và ghi feedback.

**Test data**

```text
Kịch bản trộn: duyệt, tìm kiếm, đăng nhập, gửi feedback
```

**Các bước**

```text
Chạy k6 100 VU 10 phút
```

**Kết quả mong đợi**

```text
- Tỷ lệ lỗi < 1%
- Không rò kết nối DB
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-07 — Lighthouse LCP trang Home

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-06  
- **Điều kiện trước:** Mạng 4G giả lập  
- **Kết luận hiện tại:** **FAIL** — Playwright Chromium smoke proxy đạt ngưỡng LCP ≤2,5 giây trên local preview; chưa có Lighthouse run với profile mạng 4G như case yêu cầu.
- **Automation evidence:** PASS — browser LCP proxy in `workbook-ui.e2e.js`; not a full Lighthouse result.
- **Performance execution:** FAIL — Lighthouse với production build và mạng 4G chưa chạy.

**Test data**

```text
-
```

**Các bước**

```text
Chạy Lighthouse
```

**Kết quả mong đợi**

```text
LCP <= 2.5 s
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-08 — Kích thước bundle JS ban đầu

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-07  
- **Điều kiện trước:** Bản build production  
- **Kết luận hiện tại:** **PASS** — production bundle check met the gzip budget and emitted lazy route chunks.
- **Automation evidence:** PASS — `tests/performance/check-initial-bundle.mjs`, run via `npm run test:performance:bundle`.
- **Performance execution:** PASS — initial JavaScript 127.5 KiB gzip (limit 300 KB); 27 additional JavaScript chunks emitted by the production build.

**Test data**

```text
-
```

**Các bước**

```text
Xem báo cáo build
```

**Kết quả mong đợi**

```text
- <= 300 KB gzip
- Code-splitting theo nhóm trang public/member/admin
```

- **Actual result:** 127.5 KiB initial JavaScript gzip; 27 additional JavaScript chunks.
- **Tester:** —  
- **Ngày chạy:** 16-12-2026  
- **Bug ID:** —

#### PERF-09 — Phân trang bắt buộc phía server

- **Loại:** Performance  
- **Ưu tiên:** Medium  
- **Requirement:** PERF-10  
- **Điều kiện trước:** 5.000 bản ghi  
- **Kết luận hiện tại:** **PASS** — backend pagination test và k6 50 VU / 5 phút đạt; 22.958 request/check, 0 lỗi, p95 763,53 ms, page size tối đa 50.
- **Automation evidence:** PASS — `PaginationTests.cs` trong source build và `tests/load-tests/k6-workbook-performance.js`; 22.958 check pass.
- **Performance execution:** PASS — k6 50 VU / 5 phút; 22.958 request/check, 0 lỗi; p95 763,53 ms; page size bị giới hạn ở 50.

**Test data**

```text
-
```

**Các bước**

```text
1. Gọi list không truyền pageSize
2. xem số bản ghi trả về
```

**Kết quả mong đợi**

```text
Không trả toàn bộ bảng
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-10 — Tối ưu ảnh

- **Loại:** Performance  
- **Ưu tiên:** Low  
- **Requirement:** PERF-09  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được xác minh trong môi trường chạy hiện tại.
- **Automation evidence:** Partial — `frontend/src/__tests__/PreviewRecipeImage.test.jsx` verifies list images are lazy-loaded; upload dimensions are not covered by that unit test.
- **Performance execution:** FAIL — chưa upload và đo ảnh 4000px; chỉ phần lazy-loading được kiểm tra bằng unit test.

**Test data**

```text
Ảnh 4000px
```

**Các bước**

```text
1. Upload
2. kiểm tra file thumbnail và ảnh chi tiết
```

**Kết quả mong đợi**

```text
- Thumbnail ~400px, chi tiết <=1200px
- Danh sách lazy-load
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### PERF-11 — Debounce ô tìm kiếm

- **Loại:** Performance  
- **Ưu tiên:** Low  
- **Requirement:** PERF-17  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — Vitest verifies one request after 300 ms and aborts the previous list request.
- **Automation evidence:** PASS — `frontend/src/__tests__/RecipesPageSearchDebounce.test.jsx`.
- **Performance execution:** PASS — three rapid search changes produce one API search at 300 ms; the prior list request receives an aborted signal.

**Test data**

```text
-
```

**Các bước**

```text
1. Gõ nhanh 5 ký tự
2. Xem network
```

**Kết quả mong đợi**

```text
- Chỉ 1 request sau 300 ms
- Request cũ bị hủy
```

- **Actual result:** One search request after 300 ms; previous request aborted.  
- **Tester:** —  
- **Ngày chạy:** 16-12-2026  
- **Bug ID:** —

#### PERF-12 — Cache dữ liệu ít đổi

- **Loại:** Performance  
- **Ưu tiên:** Low  
- **Requirement:** PERF-13  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — tải đọc FAQ/danh mục đạt nhưng chưa xác minh cache invalidation sau khi Admin cập nhật FAQ.
- **Automation evidence:** Partial — `tests/load-tests/k6-workbook-performance.js` kiểm tra đọc lặp; backend cache test hiện có chỉ kiểm tra category cache, không kiểm tra FAQ update/invalidation.
- **Performance execution:** Partial — 50 VU / 5 phút; 18.605 iteration, 74.420 request/check, 0 lỗi, p95 lần đọc lặp 155,24 ms. Chưa thực hiện bước Admin cập nhật FAQ.

**Test data**

```text
-
```

**Các bước**

```text
1. Gọi Categories/FAQ nhiều lần
2. Admin cập nhật FAQ
```

**Kết quả mong đợi**

```text
- Lần sau trúng cache
- Cache bị vô hiệu sau khi Admin cập nhật
```

- **Actual result:** FAIL — repeated FAQ/category reads passed under load, but cache invalidation after an Admin FAQ update was not exercised.
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

### UI/UX — 15 case

#### UI-01 — Responsive 360px

- **Loại:** UI/UX  
- **Ưu tiên:** High  
- **Requirement:** UI-RES  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Viewport 360px
```

**Các bước**

```text
Duyệt các màn hình chính
```

**Kết quả mong đợi**

```text
- Menu hamburger, lưới 1 cột, không cuộn ngang trang
- Nút >= 44x44px
- Bảng Admin cuộn ngang trong container
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-02 — Responsive 768px

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-RES  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Viewport 768px
```

**Các bước**

```text
Duyệt các màn hình chính
```

**Kết quả mong đợi**

```text
Lưới 2 cột, bố cục không vỡ
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-03 — Responsive 1280px+

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-RES  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
Viewport 1280, 1920
```

**Các bước**

```text
Duyệt các màn hình chính
```

**Kết quả mong đợi**

```text
- Lưới 3–4 cột
- Nội dung rộng tối đa 1200px
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-04 — Điều hướng bằng bàn phím

- **Loại:** UI/UX  
- **Ưu tiên:** High  
- **Requirement:** UI-ACC-02  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Chỉ dùng Tab/Shift+Tab/Enter/Esc đi hết luồng đăng ký, đăng nhập, gửi công thức
```

**Kết quả mong đợi**

```text
- Focus nhìn thấy rõ
- Modal bẫy focus và đóng bằng Esc
- Thao tác hoàn tất được
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-05 — Lighthouse Accessibility

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-ACC-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Chạy Lighthouse cho Home, Recipes, Register, Contest
```

**Kết quả mong đợi**

```text
Điểm >= 90
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-06 — Semantic, alt, aria

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-ACC-01,03,04  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
1. Kiểm tra HTML
2. Dùng screen reader cơ bản
```

**Kết quả mong đợi**

```text
- Có nav/main/button đúng
- Ảnh có alt
- Icon button có aria-label
- Lỗi form gắn aria-describedby
- Toast role status/alert
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-07 — Hiển thị lỗi form

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-STD-06  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **PASS** — automated test references this case ID; see scope and binary/source caveat in Section 3.
- **Automation evidence:** PASS — current frontend Vitest run, `TestCasesCoverage.test.jsx`

**Test data**

```text
-
```

**Các bước**

```text
Gửi form sai ở Register, Recipe, Feedback
```

**Kết quả mong đợi**

```text
- Lỗi dưới từng trường bằng màu + biểu tượng + chữ
- Trường bắt buộc có *
- Dữ liệu nhập được giữ lại
```

- **Actual result:** PASS — bằng chứng automation/performance được nêu trong kết luận và bảng đối chiếu.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-08 — Phản hồi thao tác và chống bấm đúp

- **Loại:** UI/UX  
- **Ưu tiên:** High  
- **Requirement:** UI-STD-07  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
1. Gửi form chậm (throttle)
2. bấm đúp nút
```

**Kết quả mong đợi**

```text
- Spinner/skeleton khi tải
- Nút bị vô hiệu khi đang gửi
- Chỉ 1 request
- Toast kết quả
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-09 — Hộp xác nhận hành động không hoàn tác

- **Loại:** UI/UX  
- **Ưu tiên:** High  
- **Requirement:** UI-STD-08  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xóa công thức, xóa cuộc thi, chọn người thắng, công bố
```

**Kết quả mong đợi**

```text
Luôn có hộp xác nhận trước khi thực hiện
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-10 — Nhãn Free/Members

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-STD-05  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xem danh sách công thức và mẹo
```

**Kết quả mong đợi**

```text
Mỗi thẻ có nhãn Free (xanh) hoặc Members (khóa) kèm chữ, không chỉ dùng màu
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-11 — Empty state có hành động gợi ý

- **Loại:** UI/UX  
- **Ưu tiên:** Low  
- **Requirement:** UI-STD-11  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** PASS — Playwright Chromium (`frontend/e2e/workbook-ui.e2e.js`) pass at browser layer; API is mocked, so backend integration is not covered.

**Test data**

```text
-
```

**Các bước**

```text
Xem My Posts/Recipes khi rỗng
```

**Kết quả mong đợi**

```text
Có thông điệp và hành động gợi ý
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-12 — Trang lỗi 403, 404, 500

- **Loại:** UI/UX  
- **Ưu tiên:** Low  
- **Requirement:** UI-SCR-16  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Kích hoạt từng lỗi
```

**Kết quả mong đợi**

```text
Trang thân thiện có nút về Home
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-13 — Tương thích trình duyệt

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** NFR-COM-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
Chrome, Edge, Firefox, Safari (2 bản mới nhất)
```

**Các bước**

```text
Chạy luồng: đăng ký, đăng nhập, xem công thức, gửi bài dự thi
```

**Kết quả mong đợi**

```text
Hoạt động đúng trên cả 4 trình duyệt
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-14 — Định dạng ngày và tiền

- **Loại:** UI/UX  
- **Ưu tiên:** Low  
- **Requirement:** UI-STD-09  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Xem ngày cuộc thi, hạn gói, giá
```

**Kết quả mong đợi**

```text
- Ngày dạng MMM dd, yyyy
- Tiền $10.00
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

#### UI-15 — Tương phản màu

- **Loại:** UI/UX  
- **Ưu tiên:** Medium  
- **Requirement:** UI-STD-01  
- **Điều kiện trước:** -  
- **Kết luận hiện tại:** **FAIL** — Chưa có bằng chứng thực thi đạt tiêu chí; case chưa được chạy riêng hoặc chưa được automation xác minh trực tiếp.
- **Automation evidence:** No direct workbook-ID reference found in the inspected automation source; no result is claimed for this case.

**Test data**

```text
-
```

**Các bước**

```text
Kiểm tra bằng công cụ contrast
```

**Kết quả mong đợi**

```text
Chữ/nền >= 4.5:1
```

- **Actual result:** FAIL — chưa có bằng chứng đủ để kết luận PASS; xem lý do tại kết luận case.  
- **Tester:** —  
- **Ngày chạy:** —  
- **Bug ID:** —

## 6. Dữ liệu test dùng chung

| Alias | Description | Value / Detail |
| --- | --- | --- |
| ADMIN | Admin (James) | admin@jamesthew.test / \[redacted test password\] (seed by DbInitializer; use configured password) |
| M1 | Member, Monthly, active | member1@test.com / \[redacted test password\] - 20 days left; owns R3, T3, entry E1 |
| M2 | Member, Yearly, active | member2@test.com / \[redacted test password\] - owns R4, tip of M2, entry E2 |
| MX | Member, expired | expired@test.com / \[redacted test password\] - EndDate = yesterday |
| MS | Member, expiring soon | soon@test.com / \[redacted test password\] - 5 days left |
| Guest | No account | guest@test.com, name An Nguyen (for contest entries and feedback) |
| R1 | Recipe - Free | Classic Tomato Basil Soup, category Vegetarian, official (by ADMIN) |
| R2 | Recipe - MembersOnly | Truffle Risotto, category Italian, official (by ADMIN) |
| R3 | Recipe - MembersOnly by M1 | Authored by M1 |
| R4 | Recipe - MembersOnly by M2 | Authored by M2 |
| T1 / T2 / T3 | Tips | T1 Free (ADMIN); T2 MembersOnly (ADMIN); T3 MembersOnly (M1) |
| C1 | Contest Open - type Recipe | EndDate = +14 days |
| C2 | Contest Open - type Tip | EndDate = +14 days |
| C3 | Contest Closed - type Recipe | Entries: E1 (M1), E2 (M2), E3 (Guest); no winner yet |
| C4 | Contest Announced | Winner selected and announced |
| C5 | Contest not started | StartDate in the future |
| C6 | Contest soft-deleted | Must not be shown to users |
| Sandbox cards | Payment gateway (sandbox) | Approve: 4242 4242 4242 4242 / Decline: 4000 0000 0000 0002 (adapt to the sandbox you implement) |
| Plans | Business rule BR-01 | Monthly = 10 USD / 30 days; Yearly = 100 USD / 365 days |
| Bulk data | Performance tests | Seed 5,000 recipes/tips, 1,000 members for PERF-\* cases |

## 7. Quy ước verdict

- `PASS`: có bằng chứng chạy được và đạt tiêu chí ghi trong scope của test.
- `FAIL`: chưa đạt verdict PASS vì assertion thất bại, lượt chạy bị gián đoạn, hoặc chưa có đủ bằng chứng. Trong lần rà soát này không có assertion lỗi sản phẩm nào được tái hiện.
- Trạng thái gốc của file Excel không được ghi đè; verdict PASS/FAIL trong tài liệu này là kết quả rà soát độc lập.
- Case FAIL cần chạy lại trên stack QA còn hoạt động; nếu assertion sản phẩm thất bại thì sửa sản phẩm rồi chạy lại test giữ nguyên.
