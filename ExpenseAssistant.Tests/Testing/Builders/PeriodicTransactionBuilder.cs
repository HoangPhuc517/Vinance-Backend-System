namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class PeriodicTransactionBuilder
	{
		private readonly PeriodicTransaction _periodicTransaction;

		public PeriodicTransactionBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_periodicTransaction = new PeriodicTransaction
			{
				Id = Guid.NewGuid(),
				Note = "Test Periodic Transaction",
				Amount = 100000,
				TransactionDate = now,
				TypeOfPeriod = "Monthly",
				NumberOfPeriods = 1,
				DayOfWeeks = new List<DayOfWeek>(),
				EndDate = null,
				NumberOfRepetitions = null,
				CurrentRepetitionCount = 0,
				IsActive = true,
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public PeriodicTransactionBuilder WithId(Guid id)
		{
			_periodicTransaction.Id = id;
			return this;
		}

		public PeriodicTransactionBuilder WithUserId(Guid userId)
		{
			_periodicTransaction.UserId = userId;
			return this;
		}

		public PeriodicTransactionBuilder WithUser(User user)
		{
			_periodicTransaction.UserId = user.Id;
			_periodicTransaction.User = user;
			return this;
		}

		public PeriodicTransactionBuilder WithCategoryId(Guid categoryId)
		{
			_periodicTransaction.CategoryId = categoryId;
			return this;
		}

		public PeriodicTransactionBuilder WithNote(string note)
		{
			_periodicTransaction.Note = note;
			return this;
		}

		public PeriodicTransactionBuilder WithAmount(decimal amount)
		{
			_periodicTransaction.Amount = amount;
			return this;
		}

		public PeriodicTransactionBuilder WithTransactionDate(DateTimeOffset transactionDate)
		{
			_periodicTransaction.TransactionDate = transactionDate;
			return this;
		}

		public PeriodicTransactionBuilder WithTypeOfPeriod(string typeOfPeriod)
		{
			_periodicTransaction.TypeOfPeriod = typeOfPeriod;
			return this;
		}

		public PeriodicTransactionBuilder WithNumberOfPeriods(int numberOfPeriods)
		{
			_periodicTransaction.NumberOfPeriods = numberOfPeriods;
			return this;
		}

		public PeriodicTransactionBuilder WithDayOfWeeks(List<DayOfWeek> dayOfWeeks)
		{
			_periodicTransaction.DayOfWeeks = dayOfWeeks;
			return this;
		}

		public PeriodicTransactionBuilder WithEndDate(DateTimeOffset? endDate)
		{
			_periodicTransaction.EndDate = endDate;
			return this;
		}

		public PeriodicTransactionBuilder WithNumberOfRepetitions(int? numberOfRepetitions)
		{
			_periodicTransaction.NumberOfRepetitions = numberOfRepetitions;
			return this;
		}

		public PeriodicTransactionBuilder WithCurrentRepetitionCount(int currentRepetitionCount)
		{
			_periodicTransaction.CurrentRepetitionCount = currentRepetitionCount;
			return this;
		}

		public PeriodicTransactionBuilder WithIsActive(bool isActive)
		{
			_periodicTransaction.IsActive = isActive;
			return this;
		}

		public PeriodicTransactionBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_periodicTransaction.CreatedTime = createdTime;
			_periodicTransaction.LastUpdatedTime = createdTime;
			return this;
		}

		public PeriodicTransaction Build() => _periodicTransaction;
	}
}

