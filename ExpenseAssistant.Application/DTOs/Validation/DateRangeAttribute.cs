namespace ExpenseAssistant.Application.DTOs.Validation
{
    public class DateRangeAttribute : ValidationAttribute
    {
        private readonly string _startDateProperty;

        public DateRangeAttribute(string startDateProperty)
        {
            _startDateProperty = startDateProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var endDate = (DateTimeOffset?)value;
            var startDateProperty = validationContext.ObjectType.GetProperty(_startDateProperty);
            var startDate = (DateTimeOffset?)startDateProperty?.GetValue(validationContext.ObjectInstance);

            if (endDate.HasValue && startDate.HasValue && endDate <= startDate)
            {
                return new ValidationResult("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
            }

            return ValidationResult.Success;
        }
    }
}
