
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class BudgetBuilder
	{
		private readonly Budget _budget;

		public BudgetBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_budget = new Budget
			{
				Id = Guid.NewGuid(),
				Note = "Test Budget",
				Amount = 1000000,
				AmountUsed = 0,
				StartDate = now,
				EndDate = now.AddMonths(1),
				Status = BudgetStatus.Active.ToString(),
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public BudgetBuilder WithId(Guid id)
		{
			_budget.Id = id;
			return this;
		}

		public BudgetBuilder WithUserId(Guid userId)
		{
			_budget.UserId = userId;
			return this;
		}

		public BudgetBuilder WithUser(User user)
		{
			_budget.UserId = user.Id;
			_budget.User = user;
			return this;
		}

		public BudgetBuilder WithCategoryId(Guid categoryId)
		{
			_budget.CategoryId = categoryId;
			return this;
		}

		public BudgetBuilder WithAmount(decimal amount)
		{
			_budget.Amount = amount;
			return this;
		}

		public BudgetBuilder WithAmountUsed(decimal amountUsed)
		{
			_budget.AmountUsed = amountUsed;
			return this;
		}

		public BudgetBuilder WithNote(string note)
		{
			_budget.Note = note;
			return this;
		}

		public BudgetBuilder WithStartDate(DateTimeOffset startDate)
		{
			_budget.StartDate = startDate;
			return this;
		}

		public BudgetBuilder WithEndDate(DateTimeOffset endDate)
		{
			_budget.EndDate = endDate;
			return this;
		}

		public BudgetBuilder WithStatus(string status)
		{
			_budget.Status = status;
			return this;
		}

		public BudgetBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_budget.CreatedTime = createdTime;
			_budget.LastUpdatedTime = createdTime;
			return this;
		}

		public Budget Build() => _budget;
	}
}

