namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
	public class CreateSavingTransactionRequest
	{
		public decimal Amount { get; set; }
		public string? Note { get; set; }
	}
}
