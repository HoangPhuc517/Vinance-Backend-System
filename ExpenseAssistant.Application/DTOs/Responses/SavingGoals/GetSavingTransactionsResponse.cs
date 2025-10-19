namespace ExpenseAssistant.Application.DTOs.Responses.SavingGoals
{
	public class GetSavingTransactionsResponse
	{
		public Guid Id { get; set; }
		public string? Note { get; set; }
		public decimal Amount { get; set; }
		public string? InvoiceBase64 { get; set; } = null;
		public DateTimeOffset CreatedTime { get; set; }
	}
}
