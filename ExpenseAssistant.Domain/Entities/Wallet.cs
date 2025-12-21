using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Wallet : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;
        public Guid WalletTypeId { get; set; }
        public Guid UserId { get; set; }
        public Guid? BankId { get; set; }
        public WalletType WalletType { get; set; }
        public User User { get; set; }    
        public Bank? Bank { get; set; }
		public ICollection<SavingGoal> SavingGoals { get; set; } = new List<SavingGoal>();
		public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
