using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
	public class UserProfile : BaseEntity
	{
		public DateTimeOffset DOB { get; set; } = default;
		public string Gender { get; set; } = string.Empty;
        public decimal Salary { get; set; } = default;
		public string Location { get; set; } = string.Empty;
		public string Job { get; set; } = string.Empty;
		public Guid UserId { get; set; }
		public User User { get; set; }
	}
}
