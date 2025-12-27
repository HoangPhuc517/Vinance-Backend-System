namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
	public class MembershipStatisticResponse
	{
		public Guid Id { get; set; }
		public DateTimeOffset StartDate { get; set; }
		public DateTimeOffset EndDate { get; set; }
		public bool IsAutoRenew { get; set; } = false;
		public string Source { get; set; } = null!;
		public string CreatedTime { get; set; } = null!;
        public Buyer buyer { get; set; } = null!;
		public Plan plan { get; set; } = null!;
		
	}

	public class Buyer
	{
		public string FullName { get; set; } = null!;
		public string? AvatarUrl { get; set; }
	}

	public class Plan
	{
		public string Name { get; set; } = null!;
		public decimal Price { get; set; }
	}
}
