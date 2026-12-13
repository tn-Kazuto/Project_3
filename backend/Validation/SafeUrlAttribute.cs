using System.ComponentModel.DataAnnotations;

namespace backend.Validation
{
    /// <summary>
    /// Allows only absolute HTTPS URLs, with an optional exception for app-managed upload paths.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class SafeUrlAttribute : ValidationAttribute
    {
        public bool AllowLocalUploadPath { get; set; }

        public SafeUrlAttribute()
            : base("URL must use HTTPS or an allowed local upload path.")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || value is string text && string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Success;
            }

            if (value is not string candidate)
            {
                return new ValidationResult(ErrorMessage);
            }

            var url = candidate.Trim();
            if (AllowLocalUploadPath && IsAllowedLocalUploadPath(url))
            {
                return ValidationResult.Success;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
                || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(uri.Host)
                || !string.IsNullOrEmpty(uri.UserInfo))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

        private static bool IsAllowedLocalUploadPath(string url)
        {
            if (url.StartsWith("//", StringComparison.Ordinal)
                || url.Contains('\\')
                || !url.StartsWith("/", StringComparison.Ordinal))
            {
                return false;
            }

            var path = url.Split('?', '#')[0];
            var isUploadPath = path.StartsWith("/api/upload/", StringComparison.Ordinal)
                || path.StartsWith("/uploads/", StringComparison.Ordinal);
            if (!isUploadPath)
            {
                return false;
            }

            return !path.Split('/').Any(segment => segment is "." or "..");
        }
    }
}
