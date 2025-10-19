namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
	public class GetSavingTransactionsRequest : BaseGetListRequest
	{
		public string? Keyword { get; set; }
		public DateTimeOffset? FromDate { get; set; }
		public DateTimeOffset? ToDate { get; set; }
	}
}
