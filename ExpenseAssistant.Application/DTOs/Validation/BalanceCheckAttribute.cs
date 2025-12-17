namespace ExpenseAssistant.Application.DTOs.Validation
{
    public class BalanceCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            var instance = (WalletRequest)context.ObjectInstance;
            if (instance.BankId.HasValue && instance.Balance != null)
            {
                return new ValidationResult("Có BankId thì không được nhập Balance.");
            }
            return ValidationResult.Success!;
        }
    }
}
