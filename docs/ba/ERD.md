# Entity Relationship Diagram (ERD) — James Thew Culinary Portal

## 1. Kiểm soát tài liệu & Phạm vi

| Thuộc tính | Giá trị |
|---|---|
| Sản phẩm | James Thew Culinary Portal |
| Database chuẩn | `JamesThewDb` (SQL Server) |
| Phiên bản tài liệu | **2.1** (Cập nhật theo Database Diagram chuẩn xuất từ SQL Server) |
| Ngày cập nhật | 25-12-2026 |
| Vai trò rà soát | Senior Business Analyst |
| Phạm vi ERD chính | **12 bảng nghiệp vụ cốt lõi** (11 bảng liên kết + 1 bảng độc lập `Faqs`) và **14 quan hệ Foreign Key vật lý** |
| Căn cứ đối chiếu | SSMS Database Diagram chuẩn xuất từ `JamesThewDb`, `backend/Entities/*`, `backend/Data/ApplicationDbContext.cs`, `backend/Data/DbInitializer.cs` |

### Ghi chú đối chiếu ảnh chụp SSMS với schema SQL Server thực tế

- **4 bảng có cột nằm dưới thanh cuộn** trong khung hiển thị của SSMS nhưng tồn tại vật lý trong `JamesThewDb` (xác nhận từ `backend/Entities/*` và `backend/Data/DbInitializer.cs`):
  - `Users`: `IsEmailVerified` (sau `AvatarUrl`)
  - `Payments`: `AdminShareAmount`, `ChefShareAmount` (sau `Status`)
  - `Recipes`: `ShareCount` (sau `ThumbnailUrl`)
  - `ContestEntries`: `VoteCount` (sau `IsWinner`)
- **Tên cột có dấu ngoặc vuông trên SSMS:** `Tips.[Content]` và `Announcements.[Content]` chỉ là cách SQL Server Management Studio escape tên cột `Content`. Trong sơ đồ Mermaid và câu lệnh ứng dụng, tên cột chuẩn là `Content`.
- **Thứ tự cột:** Mọi bảng trong sơ đồ ERD và từ điển dữ liệu dưới đây giữ **đúng thứ tự cột vật lý** xuất ra từ SSMS (`CreatedAt`/`UpdatedAt` trước các cột mở rộng v2 như `ContentType`, `VideoUrl`, `ThumbnailUrl`, `ShareCount`, `MediaUrl`, `Rating`).
- **Quy ước ký hiệu Mermaid:** Dùng kiểu rút gọn an toàn (`int`, `decimal`, `string`, `text`, `boolean`, `datetime`); kiểu SQL Server đầy đủ, độ dài, độ chính xác, ràng buộc `NULL`/`NOT NULL` và miền giá trị đặt trong chú thích `"..."`.
- **Ghi chú file xuất:** Tài liệu chuẩn Markdown nằm tại [`docs/ba/ERD.md`](./ERD.md). Tệp `report/ERD.docx` là bản xuất tĩnh riêng biệt và chưa được cập nhật trong lần sửa này.

---

## 2. Sơ đồ ERD Chuẩn — `JamesThewDb` (12 Bảng · 14 Khóa ngoại)

```mermaid
erDiagram
    USERS {
        int UserId PK "INT IDENTITY(1,1) NOT NULL"
        string Username UK "NVARCHAR(50) NOT NULL"
        string PasswordHash "NVARCHAR(MAX) NOT NULL"
        string FullName "NVARCHAR(100) NOT NULL"
        string Email UK "NVARCHAR(150) NOT NULL"
        string Phone "NVARCHAR(20) NULL"
        string Role "NVARCHAR(10) NOT NULL ADMIN|CHEF|MEMBER"
        string SubscriptionPlan "NVARCHAR(10) NULL MONTHLY|YEARLY"
        decimal SubscriptionAmount "DECIMAL(10,2) NULL"
        datetime SubscriptionStart "DATETIME2 NULL"
        datetime SubscriptionEnd "DATETIME2 NULL"
        datetime CreatedAt "DATETIME2 NOT NULL"
        string AvatarUrl "NVARCHAR(500) NULL"
        boolean IsEmailVerified "BIT NOT NULL default 1 (duoi thanh cuon SSMS)"
    }
    PAYMENTS {
        int PaymentId PK "INT IDENTITY(1,1) NOT NULL"
        int UserId FK "INT NOT NULL"
        string PlanType "NVARCHAR(10) NOT NULL MONTHLY|YEARLY"
        decimal Amount "DECIMAL(10,2) NOT NULL"
        datetime PaymentDate "DATETIME2 NOT NULL"
        string Status "NVARCHAR(15) NOT NULL COMPLETED|PENDING|FAILED"
        decimal AdminShareAmount "DECIMAL(10,2) NULL 10% (duoi thanh cuon SSMS)"
        decimal ChefShareAmount "DECIMAL(10,2) NULL 90% (duoi thanh cuon SSMS)"
    }
    CATEGORIES {
        int CategoryId PK "INT IDENTITY(1,1) NOT NULL"
        string CategoryName "NVARCHAR(100) NOT NULL"
        string Description "NVARCHAR(500) NULL"
    }
    RECIPES {
        int RecipeId PK "INT IDENTITY(1,1) NOT NULL"
        int AuthorId FK "INT NOT NULL"
        int CategoryId FK "INT NOT NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Ingredients "TEXT NOT NULL"
        text CookingProcedure "TEXT NOT NULL"
        string ImageUrl "NVARCHAR(500) NULL"
        boolean IsFree "BIT NOT NULL default 1"
        datetime CreatedAt "DATETIME2 NOT NULL"
        datetime UpdatedAt "DATETIME2 NULL"
        string ContentType "NVARCHAR(20) NOT NULL default ARTICLE"
        string VideoUrl "NVARCHAR(500) NULL"
        string ThumbnailUrl "NVARCHAR(500) NULL"
        int ShareCount "INT NOT NULL default 0 (duoi thanh cuon SSMS)"
    }
    TIPS {
        int TipId PK "INT IDENTITY(1,1) NOT NULL"
        int AuthorId FK "INT NOT NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Content "TEXT NOT NULL ([Content] trong SSMS)"
        boolean IsFree "BIT NOT NULL default 1"
        datetime CreatedAt "DATETIME2 NOT NULL"
        datetime UpdatedAt "DATETIME2 NULL"
        string VideoUrl "NVARCHAR(500) NULL"
    }
    FAQS {
        int FaqId PK "INT IDENTITY(1,1) NOT NULL"
        string Question "NVARCHAR(500) NOT NULL"
        text Answer "TEXT NOT NULL"
        int DisplayOrder "INT NOT NULL"
    }
    CONTESTS {
        int ContestId PK "INT IDENTITY(1,1) NOT NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Description "TEXT NOT NULL"
        string ContestType "NVARCHAR(10) NOT NULL RECIPE|TIP"
        datetime StartDate "DATETIME2 NOT NULL"
        datetime EndDate "DATETIME2 NOT NULL"
        boolean IsActive "BIT NOT NULL default 1"
        int CreatedBy FK "INT NOT NULL"
    }
    CONTEST_ENTRIES {
        int EntryId PK "INT IDENTITY(1,1) NOT NULL"
        int ContestId FK "INT NOT NULL"
        int UserId FK "INT NULL (Guest = NULL)"
        string GuestName "NVARCHAR(100) NULL"
        string GuestEmail "NVARCHAR(150) NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Ingredients "TEXT NULL"
        text CookingProcedure "TEXT NULL"
        text TipContent "TEXT NULL"
        datetime SubmittedAt "DATETIME2 NOT NULL"
        boolean IsWinner "BIT NOT NULL default 0"
        int VoteCount "INT NOT NULL default 0 (duoi thanh cuon SSMS)"
    }
    CONTEST_VOTES {
        int VoteId PK "INT IDENTITY(1,1) NOT NULL"
        int ContestEntryId FK "INT NOT NULL"
        int UserId FK "INT NULL (Guest = NULL)"
        string VoterIpOrEmail "NVARCHAR(150) NOT NULL"
        datetime VotedAt "DATETIME2 NOT NULL"
    }
    ANNOUNCEMENTS {
        int AnnouncementId PK "INT IDENTITY(1,1) NOT NULL"
        int ContestId FK "INT NULL"
        int WinnerEntryId FK "INT NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Content "TEXT NOT NULL ([Content] trong SSMS)"
        datetime PublishedAt "DATETIME2 NOT NULL"
        boolean IsEmailSent "BIT NOT NULL default 0"
    }
    FEEDBACKS {
        int FeedbackId PK "INT IDENTITY(1,1) NOT NULL"
        int RecipeId FK "INT NULL (General = NULL)"
        int UserId FK "INT NULL (Guest = NULL)"
        string SenderName "NVARCHAR(100) NOT NULL"
        string SenderEmail "NVARCHAR(150) NOT NULL"
        text Comment "TEXT NOT NULL"
        datetime CreatedAt "DATETIME2 NOT NULL"
        string MediaUrl "NVARCHAR(500) NULL"
        int Rating "INT NULL (1..5)"
    }
    NOTIFICATIONS {
        int NotificationId PK "INT IDENTITY(1,1) NOT NULL"
        int UserId FK "INT NOT NULL"
        string Title "NVARCHAR(200) NOT NULL"
        text Message "TEXT NOT NULL"
        string TargetUrl "NVARCHAR(500) NULL"
        boolean IsRead "BIT NOT NULL default 0"
        datetime CreatedAt "DATETIME2 NOT NULL"
    }

    USERS ||--o{ PAYMENTS : "UserId (Cascade)"
    USERS ||--o{ RECIPES : "AuthorId (Restrict)"
    CATEGORIES ||--o{ RECIPES : "CategoryId (Restrict)"
    USERS ||--o{ TIPS : "AuthorId (Restrict)"
    USERS ||--o{ CONTESTS : "CreatedBy (Restrict)"
    CONTESTS ||--o{ CONTEST_ENTRIES : "ContestId (Cascade)"
    USERS o|--o{ CONTEST_ENTRIES : "UserId nullable (NoAction)"
    CONTEST_ENTRIES ||--o{ CONTEST_VOTES : "ContestEntryId (Cascade)"
    USERS o|--o{ CONTEST_VOTES : "UserId nullable (NoAction)"
    CONTESTS o|--o{ ANNOUNCEMENTS : "ContestId nullable (NoAction)"
    CONTEST_ENTRIES o|--o{ ANNOUNCEMENTS : "WinnerEntryId nullable (NoAction)"
    RECIPES o|--o{ FEEDBACKS : "RecipeId nullable (NoAction)"
    USERS o|--o{ FEEDBACKS : "UserId nullable (NoAction)"
    USERS ||--o{ NOTIFICATIONS : "UserId (Cascade)"
```

### Phân nhóm miền nghiệp vụ trên 12 bảng

| Miền nghiệp vụ | Các bảng thuộc miền | Số bảng | Số cột | Vai trò chính |
|---|---|---:|---:|---|
| Identity & Billing | `Users`, `Payments` | 2 | 22 | Tài khoản, phân quyền, gói thành viên, giao dịch và chia doanh thu `10%/90%` |
| Culinary Content | `Categories`, `Recipes`, `Tips`, `Faqs` | 4 | 29 | Danh mục, công thức đa định dạng, mẹo nấu ăn và câu hỏi thường gặp |
| Contest & Announcements | `Contests`, `ContestEntries`, `ContestVotes`, `Announcements` | 4 | 32 | Tổ chức cuộc thi, bài dự thi Guest/Member, bình chọn chống trùng và công bố người thắng |
| Community & Notifications | `Feedbacks`, `Notifications` | 2 | 16 | Phản hồi/bình luận kèm đánh giá sao và thông báo trong ứng dụng |
| **Tổng cộng** | **12 bảng** (11 liên kết + `Faqs` độc lập) | **12** | **99** | **14 quan hệ Foreign Key vật lý** |

---

## 3. Ma trận 14 Quan hệ Khóa ngoại (Foreign Keys) & Ràng buộc Xóa

Mỗi dòng tương ứng **1–1** với 14 đường nối trên SSMS Database Diagram và cấu hình `OnModelCreating` trong `backend/Data/ApplicationDbContext.cs`.

| # | Bảng cha (`1` / `0..1`) | Bảng con (`N`) | Cột FK | Nullable | Bản số (Cardinality) | `OnDelete` (EF Core) | Diễn giải nghiệp vụ |
|---:|---|---|---|---|---|---|---|
| 1 | `Users` | `Payments` | `UserId` | NOT NULL | `1 — 0..*` | `Cascade` | Một người dùng có thể thực hiện nhiều giao dịch thanh toán gói thành viên. |
| 2 | `Users` | `Recipes` | `AuthorId` | NOT NULL | `1 — 0..*` | `Restrict` | Một người dùng (`ADMIN`/`CHEF`/`MEMBER`) có thể đăng nhiều công thức. Chặn xóa user nếu còn công thức. |
| 3 | `Categories` | `Recipes` | `CategoryId` | NOT NULL | `1 — 0..*` | `Restrict` | Mỗi công thức thuộc đúng một danh mục ẩm thực. Chặn xóa danh mục nếu còn công thức. |
| 4 | `Users` | `Tips` | `AuthorId` | NOT NULL | `1 — 0..*` | `Restrict` | Một tác giả có thể đăng nhiều mẹo vặt. Chặn xóa user nếu còn mẹo vặt. |
| 5 | `Users` | `Contests` | `CreatedBy` | NOT NULL | `1 — 0..*` | `Restrict` | Mỗi cuộc thi do một tài khoản quản trị tạo ra. Chặn xóa người tạo nếu còn cuộc thi. |
| 6 | `Contests` | `ContestEntries` | `ContestId` | NOT NULL | `1 — 0..*` | `Cascade` | Một cuộc thi nhận nhiều bài dự thi; xóa cuộc thi sẽ xóa các bài dự thi liên quan. |
| 7 | `Users` | `ContestEntries` | `UserId` | NULL | `0..1 — 0..*` | `NoAction` | Member nộp bài gắn `UserId`; Guest nộp bài để `UserId = NULL` và điền `GuestName`/`GuestEmail`. |
| 8 | `ContestEntries` | `ContestVotes` | `ContestEntryId` | NOT NULL | `1 — 0..*` | `Cascade` | Một bài thi nhận nhiều lượt bình chọn; xóa bài thi sẽ xóa các vote tương ứng. |
| 9 | `Users` | `ContestVotes` | `UserId` | NULL | `0..1 — 0..*` | `NoAction` | Member bình chọn gắn `UserId`; Guest để `UserId = NULL` và định danh qua `VoterIpOrEmail`. |
| 10 | `Contests` | `Announcements` | `ContestId` | NULL | `0..1 — 0..*` | `NoAction` | Thông báo kết quả gắn `ContestId`; thông báo chung để `NULL`. |
| 11 | `ContestEntries` | `Announcements` | `WinnerEntryId` | NULL | `0..1 — 0..*` | `NoAction` | Thông báo vinh danh gắn bài thắng cuộc; thông báo không phải vinh danh để `NULL`. |
| 12 | `Recipes` | `Feedbacks` | `RecipeId` | NULL | `0..1 — 0..*` | `NoAction` | Bình luận/đánh giá công thức gắn `RecipeId`; feedback chung toàn website để `NULL`. |
| 13 | `Users` | `Feedbacks` | `UserId` | NULL | `0..1 — 0..*` | `NoAction` | Member gửi feedback gắn `UserId`; Guest gửi để `NULL` kèm `SenderName`/`SenderEmail`. |
| 14 | `Users` | `Notifications` | `UserId` | NOT NULL | `1 — 0..*` | `Cascade` | Mỗi thông báo in-app thuộc về đúng một người nhận; xóa user sẽ xóa thông báo của user đó. |

### Bảng độc lập & SQL Indexes trên 12 bảng chuẩn

- **Bảng độc lập:** `Faqs` không có khóa ngoại nào nối tới bảng khác (`0 FK`).
- **Indexes & Unique Constraints (`ApplicationDbContext.OnModelCreating`):**
  - `Users(Email)` — **Unique Index**
  - `Users(Username)` — **Unique Index**
  - `ContestVotes(ContestEntryId, VoterIpOrEmail)` — **Non-unique Composite Index** (hỗ trợ kiểm tra chống bình chọn trùng)

---

## 4. Đặc tả Chi tiết 12 Bảng (SQL Server Data Dictionary)

Mọi cột được liệt kê theo **đúng thứ tự vật lý trên SSMS Database Diagram** kết hợp đối chiếu trực tiếp từ `backend/Entities/*.cs` và `backend/Data/DbInitializer.cs`.

### 4.1 `Users` (14 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `UserId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng định danh người dùng |
| 2 | `Username` | `NVARCHAR(50)` | UK | NO | Tên đăng nhập duy nhất |
| 3 | `PasswordHash` | `NVARCHAR(MAX)` | | NO | Mật khẩu băm bằng BCrypt; không bao giờ trả về client |
| 4 | `FullName` | `NVARCHAR(100)` | | NO | Họ tên hiển thị |
| 5 | `Email` | `NVARCHAR(150)` | UK | NO | Địa chỉ email duy nhất dùng để đăng nhập/thông báo |
| 6 | `Phone` | `NVARCHAR(20)` | | YES | Số điện thoại liên hệ (tùy chọn) |
| 7 | `Role` | `NVARCHAR(10)` | | NO | Default `'MEMBER'`. Giá trị: `ADMIN`, `CHEF`, `MEMBER` |
| 8 | `SubscriptionPlan` | `NVARCHAR(10)` | | YES | Gói hiện tại: `MONTHLY`, `YEARLY` (`NULL` với Admin) |
| 9 | `SubscriptionAmount` | `DECIMAL(10,2)` | | YES | Số tiền kỳ hạn hiện tại (`10.00` hoặc `100.00`) |
| 10 | `SubscriptionStart` | `DATETIME2` | | YES | Thời điểm bắt đầu kỳ hạn hiện tại |
| 11 | `SubscriptionEnd` | `DATETIME2` | | YES | Thời điểm hết hạn kỳ hạn hiện tại |
| 12 | `CreatedAt` | `DATETIME2` | | NO | Thời điểm tạo tài khoản (UTC) |
| 13 | `AvatarUrl` | `NVARCHAR(500)` | | YES | Đường dẫn ảnh đại diện |
| 14 | `IsEmailVerified` | `BIT` | | NO | Default `1` *(cột nằm dưới thanh cuộn SSMS)* |

### 4.2 `Payments` (8 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `PaymentId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng giao dịch thanh toán |
| 2 | `UserId` | `INT` | FK | NO | Tham chiếu `Users.UserId` (`OnDelete: Cascade`) |
| 3 | `PlanType` | `NVARCHAR(10)` | | NO | Gói đã mua: `MONTHLY` hoặc `YEARLY` |
| 4 | `Amount` | `DECIMAL(10,2)` | | NO | Tổng tiền USD (`10.00` tháng / `100.00` năm) |
| 5 | `PaymentDate` | `DATETIME2` | | NO | Thời điểm xử lý giao dịch (UTC) |
| 6 | `Status` | `NVARCHAR(15)` | | NO | Default `'PENDING'`. Giá trị: `COMPLETED`, `PENDING`, `FAILED` |
| 7 | `AdminShareAmount` | `DECIMAL(10,2)` | | YES | Doanh thu hoa hồng Admin `10%` *(dưới thanh cuộn SSMS)* |
| 8 | `ChefShareAmount` | `DECIMAL(10,2)` | | YES | Doanh thu chia sẻ cho Chef `90%` *(dưới thanh cuộn SSMS)* |

### 4.3 `Categories` (3 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `CategoryId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng danh mục |
| 2 | `CategoryName` | `NVARCHAR(100)` | | NO | Tên danh mục (vd: `Juices`, `Vegetarian`, `Non-Vegetarian`, `Italian`) |
| 3 | `Description` | `NVARCHAR(500)` | | YES | Mô tả phạm vi danh mục |

### 4.4 `Recipes` (14 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `RecipeId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng công thức |
| 2 | `AuthorId` | `INT` | FK | NO | Tham chiếu `Users.UserId` (`OnDelete: Restrict`) |
| 3 | `CategoryId` | `INT` | FK | NO | Tham chiếu `Categories.CategoryId` (`OnDelete: Restrict`) |
| 4 | `Title` | `NVARCHAR(200)` | | NO | Tiêu đề công thức |
| 5 | `Ingredients` | `TEXT` | | NO | Danh sách nguyên liệu chi tiết |
| 6 | `CookingProcedure` | `TEXT` | | NO | Các bước thực hiện nấu ăn |
| 7 | `ImageUrl` | `NVARCHAR(500)` | | YES | URL ảnh món ăn hoàn chỉnh |
| 8 | `IsFree` | `BIT` | | NO | Default `1` (`1` = Miễn phí; `0` = Chỉ thành viên trả phí) |
| 9 | `CreatedAt` | `DATETIME2` | | NO | Thời điểm đăng bài (UTC) |
| 10 | `UpdatedAt` | `DATETIME2` | | YES | Thời điểm chỉnh sửa gần nhất (`NULL` nếu chưa sửa) |
| 11 | `ContentType` | `NVARCHAR(20)` | | NO | Default `'ARTICLE'`. Giá trị: `ARTICLE`, `VIDEO`, `TALKSHOW`, `LIVESHOW` |
| 12 | `VideoUrl` | `NVARCHAR(500)` | | YES | URL video hướng dẫn / talkshow / livestream |
| 13 | `ThumbnailUrl` | `NVARCHAR(500)` | | YES | URL ảnh bìa video / chương trình |
| 14 | `ShareCount` | `INT` | | NO | Default `0`. Số lượt chia sẻ *(dưới thanh cuộn SSMS)* |

### 4.5 `Tips` (8 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `TipId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng mẹo nấu ăn |
| 2 | `AuthorId` | `INT` | FK | NO | Tham chiếu `Users.UserId` (`OnDelete: Restrict`) |
| 3 | `Title` | `NVARCHAR(200)` | | NO | Tiêu đề mẹo vặt |
| 4 | `Content` | `TEXT` | | NO | Nội dung chi tiết mẹo *(SSMS hiển thị `[Content]`)* |
| 5 | `IsFree` | `BIT` | | NO | Default `1` (`1` = Miễn phí; `0` = Chỉ thành viên trả phí) |
| 6 | `CreatedAt` | `DATETIME2` | | NO | Thời điểm đăng mẹo (UTC) |
| 7 | `UpdatedAt` | `DATETIME2` | | YES | Thời điểm chỉnh sửa gần nhất |
| 8 | `VideoUrl` | `NVARCHAR(500)` | | YES | URL video minh họa mẹo nấu ăn |

### 4.6 `Faqs` (4 cột — bảng độc lập)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `FaqId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng câu hỏi thường gặp |
| 2 | `Question` | `NVARCHAR(500)` | | NO | Nội dung câu hỏi |
| 3 | `Answer` | `TEXT` | | NO | Nội dung câu trả lời chi tiết |
| 4 | `DisplayOrder` | `INT` | | NO | Thứ tự hiển thị tăng dần (seed chuẩn 7 câu hỏi) |

### 4.7 `Contests` (8 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `ContestId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng cuộc thi |
| 2 | `Title` | `NVARCHAR(200)` | | NO | Tên cuộc thi |
| 3 | `Description` | `TEXT` | | NO | Thể lệ, chủ đề và mô tả chi tiết |
| 4 | `ContestType` | `NVARCHAR(10)` | | NO | Loại bài thi nhận vào: `RECIPE` hoặc `TIP` |
| 5 | `StartDate` | `DATETIME2` | | NO | Thời điểm mở nhận bài |
| 6 | `EndDate` | `DATETIME2` | | NO | Thời điểm đóng nhận bài |
| 7 | `IsActive` | `BIT` | | NO | Default `1` (trạng thái hoạt động của cuộc thi) |
| 8 | `CreatedBy` | `INT` | FK | NO | Tham chiếu `Users.UserId` của Admin tạo (`OnDelete: Restrict`) |

### 4.8 `ContestEntries` (12 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `EntryId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng bài dự thi |
| 2 | `ContestId` | `INT` | FK | NO | Tham chiếu `Contests.ContestId` (`OnDelete: Cascade`) |
| 3 | `UserId` | `INT` | FK | YES | Tham chiếu `Users.UserId` (`NoAction`); `NULL` nếu Guest nộp |
| 4 | `GuestName` | `NVARCHAR(100)` | | YES | Tên khách dự thi (`NULL` nếu Member) |
| 5 | `GuestEmail` | `NVARCHAR(150)` | | YES | Email khách dự thi (`NULL` nếu Member) |
| 6 | `Title` | `NVARCHAR(200)` | | NO | Tiêu đề bài dự thi |
| 7 | `Ingredients` | `TEXT` | | YES | Nguyên liệu (dùng cho cuộc thi `RECIPE`) |
| 8 | `CookingProcedure` | `TEXT` | | YES | Cách chế biến (dùng cho cuộc thi `RECIPE`) |
| 9 | `TipContent` | `TEXT` | | YES | Nội dung mẹo (dùng cho cuộc thi `TIP`) |
| 10 | `SubmittedAt` | `DATETIME2` | | NO | Thời điểm nộp bài (UTC) |
| 11 | `IsWinner` | `BIT` | | NO | Default `0`. Đánh dấu bài thắng cuộc |
| 12 | `VoteCount` | `INT` | | NO | Default `0`. Tổng lượt bình chọn *(dưới thanh cuộn SSMS)* |

### 4.9 `ContestVotes` (5 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `VoteId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng lượt bình chọn |
| 2 | `ContestEntryId` | `INT` | FK | NO | Tham chiếu `ContestEntries.EntryId` (`OnDelete: Cascade`) |
| 3 | `UserId` | `INT` | FK | YES | Tham chiếu `Users.UserId` (`NoAction`); `NULL` nếu Guest bình chọn |
| 4 | `VoterIpOrEmail` | `NVARCHAR(150)` | | NO | Email hoặc IP dùng phát hiện/ngăn vote trùng |
| 5 | `VotedAt` | `DATETIME2` | | NO | Thời điểm bình chọn (UTC) |

### 4.10 `Announcements` (7 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `AnnouncementId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng thông báo |
| 2 | `ContestId` | `INT` | FK | YES | Tham chiếu `Contests.ContestId` (`NoAction`); `NULL` nếu tin chung |
| 3 | `WinnerEntryId` | `INT` | FK | YES | Tham chiếu `ContestEntries.EntryId` (`NoAction`); `NULL` nếu không công bố giải |
| 4 | `Title` | `NVARCHAR(200)` | | NO | Tiêu đề thông báo |
| 5 | `Content` | `TEXT` | | NO | Nội dung thông báo *(SSMS hiển thị `[Content]`)* |
| 6 | `PublishedAt` | `DATETIME2` | | NO | Thời điểm xuất bản (UTC) |
| 7 | `IsEmailSent` | `BIT` | | NO | Default `0`. Cờ đánh dấu đã gửi email thông báo |

### 4.11 `Feedbacks` (9 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `FeedbackId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng phản hồi / đánh giá |
| 2 | `RecipeId` | `INT` | FK | YES | Tham chiếu `Recipes.RecipeId` (`NoAction`); `NULL` nếu feedback chung |
| 3 | `UserId` | `INT` | FK | YES | Tham chiếu `Users.UserId` (`NoAction`); `NULL` nếu Guest |
| 4 | `SenderName` | `NVARCHAR(100)` | | NO | Tên người gửi phản hồi |
| 5 | `SenderEmail` | `NVARCHAR(150)` | | NO | Email người gửi phản hồi |
| 6 | `Comment` | `TEXT` | | NO | Nội dung nhận xét / góp ý |
| 7 | `CreatedAt` | `DATETIME2` | | NO | Thời điểm gửi (UTC) |
| 8 | `MediaUrl` | `NVARCHAR(500)` | | YES | URL ảnh/video thành phẩm do người dùng gửi kèm |
| 9 | `Rating` | `INT` | | YES | Điểm đánh giá sao tùy chọn (`1` đến `5`) |

### 4.12 `Notifications` (7 cột)

| STT | Tên cột | Kiểu SQL Server | Khóa | Null | Mặc định / Ràng buộc & Mô tả nghiệp vụ |
|---:|---|---|---|---|---|
| 1 | `NotificationId` | `INT IDENTITY(1,1)` | PK | NO | Khóa chính tự tăng thông báo in-app |
| 2 | `UserId` | `INT` | FK | NO | Tham chiếu `Users.UserId` (`OnDelete: Cascade`) |
| 3 | `Title` | `NVARCHAR(200)` | | NO | Tiêu đề thông báo |
| 4 | `Message` | `TEXT` | | NO | Nội dung chi tiết thông báo |
| 5 | `TargetUrl` | `NVARCHAR(500)` | | YES | Đường dẫn điều hướng nội bộ khi nhấn vào thông báo |
| 6 | `IsRead` | `BIT` | | NO | Default `0` (`0` = chưa đọc; `1` = đã đọc) |
| 7 | `CreatedAt` | `DATETIME2` | | NO | Thời điểm tạo thông báo (UTC) |

---

## 5. Quy tắc Nghiệp vụ & Miền giá trị (Business Rules & Domain Enums)

| Cột / Thực thể | Miền giá trị / Công thức | Quy tắc nghiệp vụ |
|---|---|---|
| `Users.Role` | `ADMIN` \| `CHEF` \| `MEMBER` | Mặc định `MEMBER`. `GUEST` là khách chưa đăng nhập (không tạo dòng trong `Users`). |
| `SubscriptionPlan` / `Payments.PlanType` | `MONTHLY` \| `YEARLY` | `MONTHLY`: `$10.00` / `30` ngày; `YEARLY`: `$100.00` / `365` ngày. Giá trị `ANNUAL` từ dữ liệu seed/request được chuẩn hóa về `YEARLY`. |
| `Payments` Revenue Split | `AdminShareAmount` (`10%`) / `ChefShareAmount` (`90%`) | `AdminShareAmount = ROUND(Amount * 0.10, 2)`; `ChefShareAmount = Amount - AdminShareAmount`. |
| `Payments.Status` | `COMPLETED` \| `PENDING` \| `FAILED` | Trạng thái mặc định `'PENDING'`. Dữ liệu seed legacy có thể ghi `'SUCCESS'` và được normalize sang `'COMPLETED'`. |
| `Recipes.ContentType` | `ARTICLE` \| `VIDEO` \| `TALKSHOW` \| `LIVESHOW` | Mặc định `'ARTICLE'`. |
| `Recipes.IsFree` & `Tips.IsFree` | `1` (Free) \| `0` (Member-only) | `1`: công khai cho Guest. `0`: chỉ tài khoản `MEMBER` còn hạn subscription, `CHEF` hoặc `ADMIN` được xem toàn văn. |
| `Contests.ContestType` | `RECIPE` \| `TIP` | `RECIPE`: bài thi dùng `Ingredients` + `CookingProcedure`. `TIP`: bài thi dùng `TipContent`. |
| `ContestEntries` (Member vs Guest) | `UserId` vs `GuestName`/`GuestEmail` | Member nộp bài gắn `UserId NOT NULL`; Guest nộp bài để `UserId IS NULL` và bắt buộc cung cấp `GuestName`, `GuestEmail`. |
| `ContestVotes` | `(ContestEntryId, VoterIpOrEmail)` | Chống bình chọn trùng theo bài thi + email/IP; Member gắn thêm `UserId`. |
| `Announcements` | Chung vs Vinh danh | Thông báo chung: `ContestId = NULL`, `WinnerEntryId = NULL`. Công bố người thắng: gắn `ContestId` và `WinnerEntryId`. |
| `Feedbacks` | Chung vs Recipe & `Rating` | Feedback toàn website để `RecipeId = NULL`. Guest để `UserId = NULL`. `Rating` nếu có nằm trong khoảng `1..5`. |
| `Faqs` | `DisplayOrder` tăng dần | Seed chuẩn đúng `7` câu hỏi FAQ, hiển thị theo thứ tự `DisplayOrder`. |

---

## 6. Phụ lục: Bảng kỹ thuật & Mở rộng kiến trúc Microservices

Phụ lục này tách biệt khỏi ERD 12 bảng chuẩn ở mục 2 để giữ nguyên sự đối khớp 1–1 với SSMS Database Diagram do dự án xuất ra, đồng thời ghi nhận đầy đủ các bảng kỹ thuật/mở rộng có trong source code.

### 6.1 Bảng kỹ thuật `RefreshTokens` trong cùng `JamesThewDb`

Được `ApplicationDbContext` và `DbInitializer.cs` tự động tạo thêm trong `JamesThewDb` (không nằm trong 12 bảng nghiệp vụ trên sơ đồ SSMS) để phục vụ xoay vòng JWT refresh token qua HttpOnly cookie:

- **Cột (9 cột):** `RefreshTokenId` (`INT IDENTITY(1,1)` PK), `UserId` (`INT NOT NULL` FK → `Users.UserId`, `OnDelete: Cascade`), `Token` (`NVARCHAR(256) NOT NULL` **Unique Index**), `ExpiresAt` (`DATETIME2 NOT NULL`), `CreatedAt` (`DATETIME2 NOT NULL`), `CreatedByIp` (`NVARCHAR(50) NULL`), `RevokedAt` (`DATETIME2 NULL`), `RevokedByIp` (`NVARCHAR(50) NULL`), `ReplacedByToken` (`NVARCHAR(256) NULL`).
- **Index bổ sung:** `IX_RefreshTokens_UserId` (tạo bởi script tự phục hồi trong `DbInitializer.cs`).
- **Thuộc tính không ánh xạ SQL (`[NotMapped]`):** `IsExpired`, `IsRevoked`, `IsActive`.

### 6.2 Ánh xạ mở rộng sang 7 Database Microservices (Docker Compose)

Khi triển khai theo mô hình microservices (`docker-compose.yml`), 12 bảng chuẩn của `JamesThewDb` được tách và mở rộng sang 7 database chuyên biệt như sau (liên kết xuyên DB dùng ID logic / RabbitMQ Outbox, không dùng SQL FK):

| Database Microservice | Bảng tương ứng từ 12 bảng chuẩn | Bảng mở rộng đặc thù của Microservice |
|---|---|---|
| `JamesThewCatalogDb` | `Categories`, `Recipes`, `Tips`, `Faqs` | `UserEntitlementProjections`, `CatalogMigrationMarkers`, `CatalogOutboxMessages`, `CatalogProcessedEvents` |
| `JamesThewContestDb` | `Contests`, `ContestEntries`, `ContestVotes`, `Announcements` | `ContestOutboxMessages` (`OutboxMessageId` kiểu `BIGINT`), `ContestMigrationMarkers` |
| `JamesThewCommunityDb` | `Feedbacks` | `ShareLogs`, `RecipeShareBaselines`, `CommunityMigrationMarkers`, `CommunityOutboxMessages` (`CK_Feedbacks_Rating`: `1..5`) |
| `JamesThewBillingDb` | `Payments` *(C#: `BillingPayment`, có `AdminShareAmount`/`ChefShareAmount`)* | `Subscriptions`, `BillingSubscriberContacts`, `BillingExpirationMarkers`, `BillingOutboxMessages`, `BillingMigrationMarkers` |
| `JamesThewPaymentDb` | `Payments` *(C#: `PaymentRecord`, masked `CardLast4`/`CardHolderName`)* | `PaymentMigrationMarkers` |
| `JamesThewMediaDb` | *(Tách mới khỏi `UploadController`)* | `MediaUploadTickets`, `MediaOutboxMessages` |
| `JamesThewNotificationDb` | `Notifications` | `NotificationRecipients`, `NotificationDeviceTokens`, `NotificationSchedules`, `NotificationImportMarkers` |
