namespace ExpenseAssistant.Application.DTOs.Commons.Validate
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class NotFutureDateAttribute : ValidationAttribute
    {
        public NotFutureDateAttribute()
        {
            ErrorMessage = ErrorMessages.ErrorMessageNotFutureDate;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is DateTimeOffset dateValue)
            {
                if (dateValue > DateTimeOffset.Now)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            else if (value is DateTime dateTimeValue)
            {
                if (dateTimeValue > DateTime.Now)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }
}
