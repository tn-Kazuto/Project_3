# Entity Relationship Diagram (ERD) — James Thew Culinary Portal

## 1. Cách đọc và phạm vi

ERD này được dựng từ các entity, DbContext và cấu hình Compose trong repository. Có hai góc nhìn:

1. **Logical domain view:** quan hệ nghiệp vụ trên toàn sản phẩm.
2. **Physical service view:** các bảng nằm trong database mà từng service sở hữu khi chạy theo Docker Compose.

Quan hệ nét đứt trong logical view là tham chiếu bằng ID/event giữa service, không phải SQL foreign key. Quan hệ nét liền trong sơ đồ service/legacy biểu diễn quan hệ vật lý được cấu hình trong EF Core.

Các service đang import dữ liệu cũ từ JamesThewDb. Vì vậy một số bảng có bản sao/ID tương ứng trong database legacy và database mới. Đây là trạng thái chuyển đổi; database legacy không nên bị coi là chủ sở hữu nghiệp vụ lâu dài của mọi dữ liệu.

## 2. Database và service ownership

| Service | Database theo Compose | Dữ liệu nghiệp vụ chính |
|---|---|---|
| Identity / backend | JamesThewDb | Users, RefreshTokens và schema legacy ApplicationDbContext |
| Catalog | JamesThewCatalogDb | Categories, Recipes, Tips, Faqs, entitlement projection |
| Contest | JamesThewContestDb | Contests, ContestEntries, ContestVotes, Announcements |
| Community | JamesThewCommunityDb | Feedbacks, ShareLogs, baseline share count |
| Billing | JamesThewBillingDb | Subscriptions, Payments, subscriber contacts |
| Payment | JamesThewPaymentDb | PaymentRecords do Payment Service quản lý |
| Media | JamesThewMediaDb | MediaUploadTickets |
| Notification | JamesThewNotificationDb | Notifications, Recipients, DeviceTokens |

Ngoài bảng nghiệp vụ, các service có migration marker, outbox, processed-event hoặc expiration marker để hỗ trợ import và xử lý sự kiện. Danh sách entity kỹ thuật ở mục 5.

## 3. Logical business ERD xuyên service

```mermaid
erDiagram
    USERS {
        int UserId PK
        string Username UK
        string Email UK
        string Role
        string SubscriptionPlan
        datetime SubscriptionEnd
    }
    REFRESH_TOKENS {
        int RefreshTokenId PK
        int UserId FK
        string Token UK
        datetime ExpiresAt
        datetime RevokedAt
    }
    CATEGORIES {
        int CategoryId PK
        string CategoryName
    }
    RECIPES {
        int RecipeId PK
        int AuthorId
        int CategoryId FK
        string Title
        boolean IsFree
        string ContentType
    }
    TIPS {
        int TipId PK
        int AuthorId
        string Title
        boolean IsFree
    }
    FAQS {
        int FaqId PK
        string Question
        int DisplayOrder
    }
    CONTESTS {
        int ContestId PK
        int CreatedBy
        string ContestType
        datetime StartDate
        datetime EndDate
        boolean IsActive
    }
    CONTEST_ENTRIES {
        int EntryId PK
        int ContestId FK
        int UserId
        string GuestEmail
        string Title
        boolean IsWinner
    }
    CONTEST_VOTES {
        int VoteId PK
        int ContestEntryId FK
        int UserId
        string VoterKey
    }
    ANNOUNCEMENTS {
        int AnnouncementId PK
        int ContestId FK
        int WinnerEntryId FK
        string Title
        datetime PublishedAt
    }
    SUBSCRIPTIONS {
        guid SubscriptionId PK
        int UserId
        string PlanType
        datetime EndDateUtc
        string Status
    }
    BILLING_PAYMENTS {
        guid PaymentId PK
        int UserId
        guid SubscriptionId FK
        decimal Amount
        string Status
    }
    PAYMENT_RECORDS {
        guid PaymentId PK
        int UserId
        guid SubscriptionId
        decimal Amount
        string Status
    }
    FEEDBACKS {
        int FeedbackId PK
        int RecipeId
        int UserId
        string SenderEmail
        int Rating
    }
    SHARE_LOGS {
        long ShareLogId PK
        int RecipeId
        int UserId
        string Channel
    }
    MEDIA_UPLOAD_TICKETS {
        guid TicketId PK
        int UserId
        string ResourceType
        datetime ExpiresAtUtc
        datetime CompletedAtUtc
    }
    NOTIFICATIONS {
        int NotificationId PK
        int UserId
        boolean IsRead
        datetime CreatedAt
    }
    NOTIFICATION_DEVICE_TOKENS {
        int DeviceTokenId PK
        int UserId
        string Platform
    }

    USERS ||--o{ REFRESH_TOKENS : "Identity FK"
    CATEGORIES ||--o{ RECIPES : "Catalog FK"
    CONTESTS ||--o{ CONTEST_ENTRIES : "Contest FK"
    CONTEST_ENTRIES ||--o{ CONTEST_VOTES : "Contest FK"
    CONTESTS o|--o{ ANNOUNCEMENTS : "optional Contest FK"
    CONTEST_ENTRIES o|--o{ ANNOUNCEMENTS : "optional Winner FK"
    SUBSCRIPTIONS o|--o{ BILLING_PAYMENTS : "Billing FK"

    USERS ||..o{ RECIPES : "AuthorId logical"
    USERS ||..o{ TIPS : "AuthorId logical"
    USERS ||..o{ CONTESTS : "CreatedBy logical"
    USERS o|..o{ CONTEST_ENTRIES : "UserId logical"
    USERS o|..o{ CONTEST_VOTES : "UserId logical"
    USERS o|..o{ FEEDBACKS : "UserId logical"
    RECIPES o|..o{ FEEDBACKS : "RecipeId logical"
    USERS o|..o{ SHARE_LOGS : "UserId logical"
    RECIPES ||..o{ SHARE_LOGS : "RecipeId logical"
    USERS ||..o{ SUBSCRIPTIONS : "UserId logical"
    USERS ||..o{ BILLING_PAYMENTS : "UserId logical"
    USERS ||..o{ PAYMENT_RECORDS : "UserId logical"
    SUBSCRIPTIONS o|..o{ PAYMENT_RECORDS : "SubscriptionId logical"
    USERS ||..o{ MEDIA_UPLOAD_TICKETS : "UserId logical"
    USERS ||..o{ NOTIFICATIONS : "UserId logical"
    USERS ||..o{ NOTIFICATION_DEVICE_TOKENS : "UserId logical"
```

### Diễn giải các quan hệ

- Catalog có khóa ngoại Categories → Recipes. AuthorId của Recipe/Tip là ID người dùng tham chiếu Identity, không có FK xuyên database.
- Contest có FK Contest → Entry → Vote; Announcement có ContestId và WinnerEntryId nullable, được cấu hình FK trong Contest database.
- Feedback/ShareLog giữ RecipeId/UserId dạng scalar ở Community database; không xóa dữ liệu cộng đồng chỉ bằng thao tác cascade từ Identity/Catalog.
- BillingPayment.SubscriptionId có FK tới Subscription trong Billing database. UserId là tham chiếu logic tới Identity.
- Payment Service lưu PaymentRecord độc lập. SubscriptionId/UserId trong Payment database là tham chiếu logic; payment identity có thể được đối soát qua PaymentId.
- UserEntitlementProjection ở Catalog và Recipient ở Notification là projection/snapshot, không phải bản sao quan hệ FK tới Users.

## 4. ERD vật lý theo service

### 4.1 Identity — JamesThewDb

```mermaid
erDiagram
    USERS {
        int UserId PK
        string Username UK
        string PasswordHash
        string FullName
        string Email UK
        string Phone
        string Role
        string SubscriptionPlan
        decimal SubscriptionAmount
        datetime SubscriptionStart
        datetime SubscriptionEnd
        datetime CreatedAt
        string AvatarUrl
        boolean IsEmailVerified
    }
    REFRESH_TOKENS {
        int RefreshTokenId PK
        int UserId FK
        string Token UK
        datetime ExpiresAt
        datetime CreatedAt
        datetime RevokedAt
    }
    USERS ||--o{ REFRESH_TOKENS : owns
```

Identity service dùng UserId làm định danh giữa service. PasswordHash không bao giờ được trả về client.

### 4.2 Catalog — JamesThewCatalogDb

```mermaid
erDiagram
    CATEGORIES {
        int CategoryId PK
        string CategoryName
        string Description
    }
    RECIPES {
        int RecipeId PK
        int AuthorId
        string AuthorName
        int CategoryId FK
        string Title
        text Ingredients
        text CookingProcedure
        string ImageUrl
        boolean IsFree
        string ContentType
        string VideoUrl
        string ThumbnailUrl
        int ShareCount
        int FeedbackCount
        datetime CreatedAt
        datetime UpdatedAt
    }
    TIPS {
        int TipId PK
        int AuthorId
        string AuthorName
        string Title
        text Content
        boolean IsFree
        string VideoUrl
        datetime CreatedAt
        datetime UpdatedAt
    }
    FAQS {
        int FaqId PK
        string Question
        text Answer
        int DisplayOrder
    }
    USER_ENTITLEMENT_PROJECTIONS {
        int UserId PK
        string PlanType
        boolean IsActive
        datetime EndDateUtc
        datetime UpdatedAtUtc
    }
    CATEGORIES ||--o{ RECIPES : categorizes
```

AuthorId là tham chiếu Identity. UserEntitlementProjection là entitlement snapshot theo event; không có FK SQL tới Users.

### 4.3 Contest — JamesThewContestDb

```mermaid
erDiagram
    CONTESTS {
        int ContestId PK
        string Title
        text Description
        string ContestType
        datetime StartDate
        datetime EndDate
        boolean IsActive
        int CreatedBy
        string CreatorName
    }
    CONTEST_ENTRIES {
        int EntryId PK
        int ContestId FK
        int UserId
        string GuestName
        string GuestEmail
        string SubmitterName
        string SubmitterEmail
        string Title
        text Ingredients
        text CookingProcedure
        text TipContent
        datetime SubmittedAt
        boolean IsWinner
        int VoteCount
    }
    CONTEST_VOTES {
        int VoteId PK
        int ContestEntryId FK
        int UserId
        string VoterIpOrEmail
        string VoterKey
        boolean IsLegacy
        datetime VotedAt
    }
    ANNOUNCEMENTS {
        int AnnouncementId PK
        int ContestId FK
        string ContestTitle
        int WinnerEntryId FK
        string WinnerTitle
        string WinnerName
        string WinnerEmail
        string Title
        text Content
        datetime PublishedAt
        boolean IsEmailSent
    }
    CONTESTS ||--o{ CONTEST_ENTRIES : accepts
    CONTEST_ENTRIES ||--o{ CONTEST_VOTES : receives
    CONTESTS o|--o{ ANNOUNCEMENTS : announces
    CONTEST_ENTRIES o|--o{ ANNOUNCEMENTS : winner
```

ContestEntry.UserId và Contest.CreatedBy là tham chiếu logic Identity. Guest entry được biểu diễn bằng UserId null và thông tin Guest; schema còn lưu SubmitterName/SubmitterEmail snapshot. ContestVotes có unique index lọc theo ContestEntryId + VoterKey với IsLegacy = false. Contest hiện có IsActive và ngày bắt đầu/kết thúc; trạng thái Open/Closed/Announced không phải cột riêng trong record service.

### 4.4 Community — JamesThewCommunityDb

```mermaid
erDiagram
    FEEDBACKS {
        int FeedbackId PK
        int RecipeId
        string RecipeTitle
        int UserId
        string SenderName
        string SenderEmail
        text Comment
        string MediaUrl
        int Rating
        datetime CreatedAt
    }
    SHARE_LOGS {
        long ShareLogId PK
        int RecipeId
        int UserId
        string Channel
        datetime SharedAtUtc
    }
    RECIPE_SHARE_BASELINES {
        int RecipeId PK
        int LegacyShareCount
    }
```

RecipeId/UserId là ID tham chiếu logic; database Community không cấu hình FK tới Catalog hoặc Identity. Rating có check constraint: null hoặc từ 1 đến 5. RecipeShareBaselines giữ số share được import trước khi có ShareLogs mới.

### 4.5 Billing — JamesThewBillingDb

```mermaid
erDiagram
    SUBSCRIPTIONS {
        guid SubscriptionId PK
        int UserId
        string PlanType
        decimal Amount
        datetime StartDateUtc
        datetime EndDateUtc
        string Status
        guid SourcePaymentId
        int LegacySourceUserId
        datetime CreatedAtUtc
    }
    PAYMENTS {
        guid PaymentId PK
        int UserId
        guid SubscriptionId FK
        string PlanType
        decimal Amount
        datetime PaymentDateUtc
        string Status
        string IdempotencyKey
        int LegacySourcePaymentId
    }
    BILLING_SUBSCRIBER_CONTACTS {
        int UserId PK
        string Email
        datetime UpdatedAtUtc
    }
    BILLING_EXPIRATION_MARKERS {
        guid SubscriptionId PK
        int UserId
        datetime ExpiredAtUtc
        datetime ProcessedAtUtc
    }
    SUBSCRIPTIONS o|--o{ PAYMENTS : source
```

UserId trong Billing là định danh Identity, không phải FK database. SubscriptionId trên Payment có FK và delete restrict. Payments có unique index cho UserId + IdempotencyKey; LegacySource IDs dùng để chống import lặp.

### 4.6 Payment — JamesThewPaymentDb

```mermaid
erDiagram
    PAYMENT_RECORDS {
        guid PaymentId PK
        int UserId
        guid SubscriptionId
        string PlanType
        decimal Amount
        string CardLast4
        string CardHolderName
        datetime PaymentDateUtc
        string Status
        string IdempotencyKey
        int LegacySourcePaymentId
    }
```

PaymentRecord là ledger của Payment Service, không có FK SQL tới User/Subscription hoặc Billing.Payment. Schema chỉ lưu CardLast4/CardHolderName, không có PAN/CVV.

### 4.7 Media — JamesThewMediaDb

```mermaid
erDiagram
    MEDIA_UPLOAD_TICKETS {
        guid TicketId PK
        int UserId
        string ResourceType
        string ContentType
        long ExpectedBytes
        string PublicId
        datetime CreatedAtUtc
        datetime ExpiresAtUtc
        datetime CompletedAtUtc
        long UploadedBytes
        string Format
        long Version
        string SecureUrl
    }
```

UserId là tham chiếu Identity. Ticket giữ trạng thái vòng đời upload; file thực tế nằm ở media provider/CDN, không nằm trong SQL.

### 4.8 Notification — JamesThewNotificationDb

```mermaid
erDiagram
    NOTIFICATIONS {
        int NotificationId PK
        int UserId
        string Title
        string Message
        string TargetUrl
        boolean IsRead
        datetime CreatedAt
        string EventKey UK
    }
    NOTIFICATION_RECIPIENTS {
        int UserId PK
        string Email
        string Role
        string PlanType
        datetime SubscriptionEndUtc
        boolean IsActive
        datetime UpdatedAt
    }
    NOTIFICATION_DEVICE_TOKENS {
        int DeviceTokenId PK
        int UserId
        string Token UK
        string Platform
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
```

UserId là tham chiếu logic Identity. NotificationRecipients lưu snapshot người nhận để phục vụ broadcast; token có unique index theo Token; EventKey có unique index khi khác null để chống xử lý trùng.

## 5. Bảng kỹ thuật và migration

| Service | Bảng hỗ trợ |
|---|---|
| Catalog | CatalogMigrationMarkers, CatalogOutboxMessages, CatalogProcessedEvents, UserEntitlementProjections |
| Contest | ContestOutboxMessages, ContestMigrationMarkers |
| Community | CommunityOutboxMessages, CommunityMigrationMarkers, RecipeShareBaselines |
| Billing | BillingOutboxMessages, BillingMigrationMarkers, BillingExpirationMarkers, BillingSubscriberContacts |
| Payment | PaymentMigrationMarkers |
| Media | MediaOutboxMessages |
| Notification | NotificationImportMarkers |
| Identity legacy | ApplicationDbContext còn khai báo Users, Payments, Categories, Recipes, Tips, Contests, ContestEntries, Announcements, Feedbacks, Faqs, ContestVotes, Notifications, RefreshTokens |

Outbox ghi payload và trạng thái phát; migration marker ngăn import một lần bị lặp. Những bảng này là dữ liệu vận hành, không phải nghiệp vụ do người dùng trực tiếp quản lý.

## 6. ERD schema legacy — ApplicationDbContext

ApplicationDbContext hiện vẫn chứa schema nguồn cũ và được các importer dùng để khởi tạo dữ liệu riêng của service. Các quan hệ dưới đây là quan hệ EF Core trong legacy database.

```mermaid
erDiagram
    USERS {
        int UserId PK
        string Username UK
        string Email UK
        string Role
        datetime SubscriptionEnd
    }
    PAYMENTS {
        int PaymentId PK
        int UserId FK
        string PlanType
        decimal Amount
        string Status
    }
    CATEGORIES {
        int CategoryId PK
        string CategoryName
    }
    RECIPES {
        int RecipeId PK
        int AuthorId FK
        int CategoryId FK
        string Title
        boolean IsFree
    }
    TIPS {
        int TipId PK
        int AuthorId FK
        string Title
        boolean IsFree
    }
    CONTESTS {
        int ContestId PK
        int CreatedBy FK
        string ContestType
        datetime StartDate
        datetime EndDate
    }
    CONTEST_ENTRIES {
        int EntryId PK
        int ContestId FK
        int UserId
        string GuestEmail
        string Title
        boolean IsWinner
    }
    CONTEST_VOTES {
        int VoteId PK
        int ContestEntryId FK
        int UserId
        string VoterIpOrEmail
    }
    ANNOUNCEMENTS {
        int AnnouncementId PK
        int ContestId FK
        int WinnerEntryId FK
        string Title
    }
    FEEDBACKS {
        int FeedbackId PK
        int RecipeId
        int UserId
        string SenderEmail
        int Rating
    }
    NOTIFICATIONS {
        int NotificationId PK
        int UserId FK
        string Title
        boolean IsRead
    }
    REFRESH_TOKENS {
        int RefreshTokenId PK
        int UserId FK
        string Token UK
    }
    FAQS {
        int FaqId PK
        string Question
        int DisplayOrder
    }

    USERS ||--o{ PAYMENTS : pays
    USERS ||--o{ RECIPES : authors
    USERS ||--o{ TIPS : authors
    CATEGORIES ||--o{ RECIPES : classifies
    USERS ||--o{ CONTESTS : creates
    CONTESTS ||--o{ CONTEST_ENTRIES : accepts
    USERS o|--o{ CONTEST_ENTRIES : submits
    CONTEST_ENTRIES ||--o{ CONTEST_VOTES : receives
    USERS o|--o{ CONTEST_VOTES : casts
    CONTESTS o|--o{ ANNOUNCEMENTS : has
    CONTEST_ENTRIES o|--o{ ANNOUNCEMENTS : wins
    RECIPES o|--o{ FEEDBACKS : receives
    USERS o|--o{ FEEDBACKS : sends
    USERS ||--o{ NOTIFICATIONS : receives
    USERS ||--o{ REFRESH_TOKENS : owns
```

Legacy relationship mapping khai báo Recipe → User/Category, Tip → User, Contest → Creator, Entry → Contest/User, Announcement → Contest/WinnerEntry, Feedback → Recipe/User, Vote → Entry/User, Notification/RefreshToken → User. Một số quan hệ có delete-restrict/no-action để tránh xóa dây chuyền; xem cấu hình OnModelCreating trước khi viết migration.

## 7. Từ điển dữ liệu cốt lõi

| Entity | Mô tả | Khóa/điểm dữ liệu chính |
|---|---|---|
| User | Tài khoản và quyền | UserId, Username, PasswordHash, FullName, Email, Phone, Role, SubscriptionPlan/Amount/Start/End, AvatarUrl, IsEmailVerified |
| Recipe | Công thức và nội dung media | RecipeId, AuthorId/Name, CategoryId, Title, Ingredients, CookingProcedure, IsFree, ContentType, ImageUrl, VideoUrl, ThumbnailUrl, CreatedAt/UpdatedAt |
| Tip | Mẹo nấu ăn | TipId, AuthorId/Name, Title, Content, IsFree, VideoUrl, CreatedAt/UpdatedAt |
| Contest | Thể lệ/cuộc thi | ContestId, Title, Description, ContestType, StartDate, EndDate, IsActive, CreatedBy/CreatorName |
| ContestEntry | Bài dự thi của Guest/Member | EntryId, ContestId, nullable UserId, GuestName/Email, SubmitterName/Email, Title, Ingredients, CookingProcedure, TipContent, IsWinner, VoteCount |
| ContestVote | Vote của người dùng/Guest | VoteId, ContestEntryId, nullable UserId, VoterIpOrEmail, VoterKey, IsLegacy, VotedAt |
| Announcement | Thông báo kết quả | AnnouncementId, nullable ContestId/WinnerEntryId, ContestTitle, WinnerTitle/Name/Email, Title, Content, PublishedAt, IsEmailSent |
| Subscription | Kỳ thành viên | SubscriptionId, UserId, PlanType, Amount, StartDateUtc, EndDateUtc, Status, SourcePaymentId |
| Payment | Giao dịch | PaymentId, UserId, nullable SubscriptionId, PlanType, Amount, PaymentDate, Status, IdempotencyKey |
| Feedback | Phản hồi recipe hoặc website | FeedbackId, nullable RecipeId/UserId, SenderName/Email, Comment, MediaUrl, nullable Rating, CreatedAt |
| UploadTicket | Phiên cấp quyền upload | TicketId, UserId, ResourceType, ContentType, ExpectedBytes, PublicId, ExpiresAtUtc, CompletedAtUtc, SecureUrl |
| Notification | Thông báo tài khoản | NotificationId, UserId, Title, Message, TargetUrl, IsRead, CreatedAt, EventKey |

## 8. Quy ước dữ liệu và điểm cần xác nhận

- Các ID giữa database/service là định danh logic; khi cần tham chiếu phải đảm bảo event/import giữ nguyên ID hoặc ánh xạ ID ổn định.
- Tên bảng/cột cuối cùng do EF Core mapping/migrations quyết định; Mermaid ghi tên entity/table nghiệp vụ chính.
- SubscriptionPlan ở User legacy và SubscriptionRecord mới là hai representation khác nhau; không gộp thành một bảng khi đối chiếu báo cáo.
- Billing có Payments và Payment Service có PaymentRecords. Cần chốt service nào là system of record cho trạng thái giao dịch, và quy trình reconciliation khi 2 record lệch.
- Announcement lưu cả ID liên kết và snapshot tên/title/email; cần chốt chính sách snapshot khi người thắng thay email hoặc bị xóa.
- UserEntitlementProjection có thể cập nhật bất đồng bộ từ event; cần chốt SLA đồng bộ và hành vi khi projection trễ.
- Cần xác nhận retention/ẩn/xóa dữ liệu cá nhân trong Guest entry, feedback, vote, notification và media metadata.



