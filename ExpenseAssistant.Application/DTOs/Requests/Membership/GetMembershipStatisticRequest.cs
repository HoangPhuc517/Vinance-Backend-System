namespace ExpenseAssistant.Application.DTOs.Requests.Membership
{
	public class GetMembershipStatisticRequest : BaseGetListRequest
	{
		public string? Keyword { get; set; }
		public string? FromDate { get; set; }
		public string? ToDate { get; set; }
		public bool? IsAutoRenew { get; set; }
		public Guid? SubscriptionId { get; set; }
	}
}
