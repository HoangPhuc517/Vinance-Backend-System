namespace ExpenseAssistant.Application.DTOs.Validation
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

            var now = DateTime.UtcNow;
            var dateNow = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero);
            var dateNowParse = DateTimeHelper.ParseToUtc(dateNow.ToString("dd/MM/yyyy"));

            if (value is DateTimeOffset dateValue)
            {
                var dateValueParse = DateTimeHelper.ParseToUtc(dateValue.ToString("dd/MM/yyyy"));
                if (dateValueParse > dateNowParse)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            else if (value is DateTime dateTimeValue)
            {
                var dateTimeParse = DateTimeHelper.ParseToUtc(dateTimeValue.ToString("dd/MM/yyyy"));
                if (dateTimeParse > dateNowParse)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }
}
