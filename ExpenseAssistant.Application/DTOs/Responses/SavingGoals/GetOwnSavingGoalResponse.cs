
namespace ExpenseAssistant.Application.DTOs.Responses.SavingGoals
{
	public class GetOwnSavingGoalResponse 
	{
		public Guid Id { get; set; }
		public decimal TargetAmount { get; set; }
		public decimal AmountAvailable { get; set; } = 0;
		public string? Note { get; set; }
		public DateTimeOffset StartDate { get; set; }
		public DateTimeOffset EndDate { get; set; }
		public DateTimeOffset? CompleteDate { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public string Status { get; set; } = SavingGoalStatus.Active.ToString();
		public WalletDetail Wallet { get; set; }
		public SavingTypeDetail SavingType { get; set; }
	}

	public class WalletDetail
	{
		public Guid Id { get; set; }
		public decimal Balance { get; set; }
		public BankDetail Bank { get; set; }
	}

	public class BankDetail
	{
		public Guid Id { get; set; }
		public string? Icon { get; set; }
		public string? Logo { get; set; }
		public string BankName { get; set; } 
		public string FullBankName { get; set; } 
		public string BankNumber { get; set; } 
		public string HolderName { get; set; }
		public decimal Accumulated { get; set; }
	}

	public class SavingTypeDetail
	{
		public Guid Id { get; set; }
		public string Name { get; set; } 
		public string? Icon { get; set; }
	}

}
