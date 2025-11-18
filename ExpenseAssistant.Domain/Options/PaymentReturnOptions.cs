namespace ExpenseAssistant.Domain.Options
{
	public class PaymentReturnOptions
	{
		public const string SectionName = "PaymentReturn";
		public string SuccessUrl { get; set; } = string.Empty;
		public string CancelUrl { get; set; } = string.Empty;
	}
}


