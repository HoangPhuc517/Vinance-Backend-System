using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class SavingGoalBuilder
	{
		private readonly SavingGoal _savingGoal;

		public SavingGoalBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				TargetAmount = 10000000,
				AmountAvailable = 0,
				Note = "Test Saving Goal",
				StartDate = now,
				EndDate = now.AddMonths(12),
				CompleteDate = null,
				Status = SavingGoalStatus.Active.ToString(),
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public SavingGoalBuilder WithId(Guid id)
		{
			_savingGoal.Id = id;
			return this;
		}

		public SavingGoalBuilder WithUserId(Guid userId)
		{
			_savingGoal.UserId = userId;
			return this;
		}

		public SavingGoalBuilder WithUser(User user)
		{
			_savingGoal.UserId = user.Id;
			_savingGoal.User = user;
			return this;
		}

		public SavingGoalBuilder WithSavingTypeId(Guid savingTypeId)
		{
			_savingGoal.SavingTypeId = savingTypeId;
			return this;
		}

		public SavingGoalBuilder WithSavingType(SavingType savingType)
		{
			_savingGoal.SavingTypeId = savingType.Id;
			_savingGoal.SavingType = savingType;
			return this;
		}

		public SavingGoalBuilder WithTargetAmount(decimal targetAmount)
		{
			_savingGoal.TargetAmount = targetAmount;
			return this;
		}

		public SavingGoalBuilder WithAmountAvailable(decimal amountAvailable)
		{
			_savingGoal.AmountAvailable = amountAvailable;
			return this;
		}

		public SavingGoalBuilder WithNote(string note)
		{
			_savingGoal.Note = note;
			return this;
		}

		public SavingGoalBuilder WithStartDate(DateTimeOffset startDate)
		{
			_savingGoal.StartDate = startDate;
			return this;
		}

		public SavingGoalBuilder WithEndDate(DateTimeOffset endDate)
		{
			_savingGoal.EndDate = endDate;
			return this;
		}

		public SavingGoalBuilder WithCompleteDate(DateTimeOffset? completeDate)
		{
			_savingGoal.CompleteDate = completeDate;
			return this;
		}

		public SavingGoalBuilder WithStatus(string status)
		{
			_savingGoal.Status = status;
			return this;
		}

		public SavingGoalBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_savingGoal.CreatedTime = createdTime;
			_savingGoal.LastUpdatedTime = createdTime;
			return this;
		}

		public SavingGoal Build() => _savingGoal;
	}
}

