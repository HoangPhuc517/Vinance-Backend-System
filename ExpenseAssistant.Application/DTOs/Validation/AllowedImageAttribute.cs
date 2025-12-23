namespace ExpenseAssistant.Application.DTOs.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public class AllowedImageAttribute : ValidationAttribute
    {
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private readonly long _maxFileSizeInBytes = 5 * 1024 * 1024; // 5MB

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file == null)
                return ValidationResult.Success; // không bắt buộc, chỉ validate khi có file

            // Kiểm tra dung lượng
            if (file.Length > _maxFileSizeInBytes)
                return new ValidationResult($"Kích thước ảnh không được vượt quá 5MB.");

            // Kiểm tra phần mở rộng file
            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return new ValidationResult($"Chỉ chấp nhận các định dạng ảnh: {string.Join(", ", _allowedExtensions)}");

            var instance = validationContext.ObjectInstance;
            var aseKeyProperty = instance.GetType().GetProperty("AseKey");
            if (aseKeyProperty != null)
            {
                var aseKeyValue = aseKeyProperty.GetValue(instance) as string;
                if (!string.IsNullOrWhiteSpace(aseKeyValue))
                {
                    return ValidationResult.Success;
                }
            }

            if (!file.ContentType.StartsWith("image/"))
                return new ValidationResult("File tải lên phải là ảnh hợp lệ.");

            return ValidationResult.Success;
        }
    }
}
