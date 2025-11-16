namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
	public class GetSavingTransactionsRequest : BaseGetListRequest
	{
		public string? Keyword { get; set; }
		public string? FromDate { get; set; }
		public string? ToDate { get; set; }
	}
}
