using Microsoft.AspNetCore.Identity;

namespace ExpenseAssistant.Domain.Entities
{
	public class User : IdentityUser<Guid>
	{
		public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
		public string? FacebookId { get; set; }
		public string? GoogleId { get; set; }
		public bool IsActive { get; set; }
		public decimal Balance { get; set; } = 0;
		public DateTimeOffset? LastAccessTime { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }

		public UserProfile Profile { get; set; } = new UserProfile();
		public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
		public ICollection<Report> Reports { get; set; } = new List<Report>();
		public ICollection<SavingGoal> SavingGoals { get; set; } = new List<SavingGoal>();
		public ICollection<Event> Events { get; set; } = new List<Event>();
		public ICollection<PersonalCategory> PersonalCategories { get; set; } = new List<PersonalCategory>();
		public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
		public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
		public ICollection<UserDevice> UserDevices { get; set; } = new List<UserDevice>();
        public ICollection<PeriodicTransaction> PeriodicTransactions { get; set; } = new List<PeriodicTransaction>();
        public ICollection<Debt> Debts { get; set; } = new List<Debt>();
        public ICollection<Bank> Banks { get; set; } = new List<Bank>();
		public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
		public ICollection<EventMember> EventMembers { get; set; } = new List<EventMember>();
		public ICollection<Gmail> Gmails { get; set; } = new List<Gmail>();
	}
}
