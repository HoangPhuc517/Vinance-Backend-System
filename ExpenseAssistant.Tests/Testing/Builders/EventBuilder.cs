
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class EventBuilder
	{
		private readonly Event _event;

		public EventBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_event = new Event
			{
				Id = Guid.NewGuid(),
				Name = "Test Event",
				Amount = null,
				Note = "Test Note",
				StartDate = now,
				EndDate = now.AddDays(7),
				Status = EventStatus.NotStarted.ToString(),
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public EventBuilder WithId(Guid id)
		{
			_event.Id = id;
			return this;
		}

		public EventBuilder WithUserId(Guid userId)
		{
			_event.UserId = userId;
			return this;
		}

		public EventBuilder WithUser(User user)
		{
			_event.UserId = user.Id;
			_event.User = user;
			return this;
		}

		public EventBuilder WithName(string name)
		{
			_event.Name = name;
			return this;
		}

		public EventBuilder WithAmount(decimal? amount)
		{
			_event.Amount = amount;
			return this;
		}

		public EventBuilder WithNote(string note)
		{
			_event.Note = note;
			return this;
		}

		public EventBuilder WithStartDate(DateTimeOffset startDate)
		{
			_event.StartDate = startDate;
			return this;
		}

		public EventBuilder WithEndDate(DateTimeOffset endDate)
		{
			_event.EndDate = endDate;
			return this;
		}

		public EventBuilder WithStatus(string status)
		{
			_event.Status = status;
			return this;
		}

		public EventBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_event.CreatedTime = createdTime;
			_event.LastUpdatedTime = createdTime;
			return this;
		}

		public Event Build() => _event;
	}
}

