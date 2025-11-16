
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class DebtBuilder
	{
		private readonly Debt _debt;

		public DebtBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_debt = new Debt
			{
				Id = Guid.NewGuid(),
				Owner = "Test Owner",
				Type = "Borrow",
				Amount = 1000000,
				Remain = 1000000,
				EstimateDate = now.AddMonths(1),
				IsPaid = false,
				TransactionId = Guid.NewGuid(),
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public DebtBuilder WithId(Guid id)
		{
			_debt.Id = id;
			return this;
		}

		public DebtBuilder WithUserId(Guid userId)
		{
			_debt.UserId = userId;
			return this;
		}

		public DebtBuilder WithUser(User user)
		{
			_debt.UserId = user.Id;
			_debt.User = user;
			return this;
		}

		public DebtBuilder WithOwner(string owner)
		{
			_debt.Owner = owner;
			return this;
		}

		public DebtBuilder WithType(string type)
		{
			_debt.Type = type;
			return this;
		}

		public DebtBuilder WithAmount(decimal amount)
		{
			_debt.Amount = amount;
			_debt.Remain = amount;
			return this;
		}

		public DebtBuilder WithRemain(decimal remain)
		{
			_debt.Remain = remain;
			return this;
		}

		public DebtBuilder WithEstimateDate(DateTimeOffset? estimateDate)
		{
			_debt.EstimateDate = estimateDate;
			return this;
		}

		public DebtBuilder WithIsPaid(bool isPaid)
		{
			_debt.IsPaid = isPaid;
			return this;
		}

		public DebtBuilder WithTransactionId(Guid transactionId)
		{
			_debt.TransactionId = transactionId;
			return this;
		}

		public DebtBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_debt.CreatedTime = createdTime;
			_debt.LastUpdatedTime = createdTime;
			return this;
		}

		public Debt Build() => _debt;
	}
}

