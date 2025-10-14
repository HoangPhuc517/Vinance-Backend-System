using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
	public class UserProfile : BaseEntity
	{
		public DateTimeOffset DOB { get; set; }
		public string Gender { get; set; }
		public decimal Salary { get; set; }
		public string Location { get; set; }
		public string Job { get; set; }
		public Guid UserId { get; set; }
		public User User { get; set; }
	}
}
