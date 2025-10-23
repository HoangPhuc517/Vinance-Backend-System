namespace ExpenseAssistant.Application.DTOs.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTimeOffset date && date < DateTimeOffset.UtcNow.Date)
            {
                return new ValidationResult("Không thể chọn ngày trong quá khứ.");
            }
            return ValidationResult.Success;
        }
    }
}
