namespace JamesThew.Shared.Contracts.Events;

/// <summary>
/// Sự kiện khi công thức mới được xuất bản (kích hoạt thông báo độc giả)
/// </summary>
public record RecipePublishedEvent(
    int RecipeId,
    string Title,
    string CategoryName,
    bool IsFree,
    string ContentType,
    int AuthorId,
    DateTime PublishedAt
);

/// <summary>
/// Sự kiện Pub/Sub (Fanout) quảng bá khi Đầu bếp James Thew đăng công thức mới cho toàn bộ hội viên trả phí
/// </summary>
public record ChefRecipePublishedEvent(
    int RecipeId,
    string Title,
    string CategoryName,
    string ChefName,
    bool IsFree,
    string ContentType,
    int AuthorId,
    DateTime PublishedAt
);

