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

            DateTime utcNow = DateTime.UtcNow;

            TimeZoneInfo vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

            DateTime vnNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, vnTimeZone);

            DateTime todayVn = vnNow.Date;

            DateTime inputDate;

            if (value is DateTimeOffset dto)
            {
                inputDate = TimeZoneInfo.ConvertTime(dto, vnTimeZone).Date;
            }
            else if (value is DateTime dt)
            {
                inputDate = dt.Date;
            }
            else
            {
                return ValidationResult.Success;
            }

            if (inputDate > todayVn)
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
