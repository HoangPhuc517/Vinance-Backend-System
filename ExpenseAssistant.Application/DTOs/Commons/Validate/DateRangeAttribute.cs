using System.Reflection;

namespace ExpenseAssistant.Application.DTOs.Commons.Validate
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DateRangeAttribute : ValidationAttribute
    {
        private readonly string _startProperty;
        private readonly string _endProperty;

        public DateRangeAttribute(string startProperty, string endProperty)
        {
            _startProperty = startProperty;
            _endProperty = endProperty;
            ErrorMessage = "Ngày kết thúc không được nhỏ hơn ngày bắt đầu.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            var startProp = validationContext.ObjectType.GetProperty(_startProperty, BindingFlags.Public | BindingFlags.Instance);
            var endProp = validationContext.ObjectType.GetProperty(_endProperty, BindingFlags.Public | BindingFlags.Instance);

            if (startProp == null || endProp == null)
                return new ValidationResult($"Không tìm thấy thuộc tính {_startProperty} hoặc {_endProperty}.");

            var startValue = startProp.GetValue(validationContext.ObjectInstance);
            var endValue = endProp.GetValue(validationContext.ObjectInstance);

            // Nếu 1 trong 2 null => bỏ qua validation (hoặc tuỳ bạn muốn require)
            if (startValue == null || endValue == null)
                return ValidationResult.Success;

            // Chuyển mọi thứ về DateTimeOffset để so sánh an toàn (không mất offset)
            if (TryConvertToDateTimeOffset(startValue, out var startDto) &&
                TryConvertToDateTimeOffset(endValue, out var endDto))
            {
                if (endDto < startDto)
                {
                    // có thể hiển thị field name để rõ hơn
                    return new ValidationResult(ErrorMessage);
                }

                return ValidationResult.Success;
            }

            // Nếu không convert được, trả success hoặc error tuỳ bạn. Ở đây trả error để dễ debug.
            return new ValidationResult($"Không thể so sánh ngày của {_startProperty} và {_endProperty} (kiểu không hợp lệ).");
        }

        private static bool TryConvertToDateTimeOffset(object? value, out DateTimeOffset dto)
        {
            dto = default;

            if (value is DateTimeOffset dOffset)
            {
                dto = dOffset;
                return true;
            }

            if (value is DateTime dt)
            {
                // Nếu DateTime.Kind = Unspecified, giả sử nó là UTC hoặc local tùy policy.
                // Ở đây mình sẽ coi Unspecified là Local rồi convert sang DateTimeOffset bằng ToUniversalTime() để so sánh.
                var kind = dt.Kind;
                if (kind == DateTimeKind.Unspecified)
                {
                    // nếu bạn muốn thay đổi: có thể treat Unspecified như UTC bằng SpecifyKind(..., Utc)
                    dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);
                }

                dto = new DateTimeOffset(dt.ToUniversalTime());
                return true;
            }

            // Nếu là string (ít có khả năng vì model binding thường đã parse) — thử parse linh hoạt
            if (value is string s && !string.IsNullOrWhiteSpace(s))
            {
                if (DateTimeOffset.TryParse(s, out var parsed))
                {
                    dto = parsed;
                    return true;
                }
            }

            return false;
        }
    }
}
