
namespace ExpenseAssistant.Application.DTOs.Responses.MemberShip
{
	public class MembershipFeatureInfo
	{
		public Guid? MembershipId { get; set; }
		public Guid? SubscriptionId { get; set; }
		public string? SubscriptionName { get; set; }
		public DateTimeOffset? EndDate { get; set; }
		public bool IsActive { get; set; }
		public Dictionary<FeatureType, FeaturePermissionInfo> Features { get; set; } = new();
	}

	public class FeaturePermissionInfo
	{
		public bool IsEnabled { get; set; }
		public int? MaxLimit { get; set; }
		public int CurrentUsage { get; set; }
	}
}
