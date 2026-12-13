using System.ComponentModel.DataAnnotations;

namespace backend.Validation
{
    /// <summary>
    /// Accepts only root-relative paths so notifications cannot redirect users to another scheme or host.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class SafeInternalPathAttribute : ValidationAttribute
    {
        public SafeInternalPathAttribute()
            : base("Target URL must be an app-local path.")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || value is string text && string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Success;
            }

            if (value is not string path
                || !path.StartsWith("/", StringComparison.Ordinal)
                || path.StartsWith("//", StringComparison.Ordinal)
                || path.Contains('\\')
                || path.Any(char.IsControl))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
