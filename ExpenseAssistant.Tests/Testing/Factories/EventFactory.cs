
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class EventFactory
	{
		public static Event CreateDefault(User user, string? name = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new EventBuilder()
				.WithUser(user)
				.WithName(name ?? "Test Event")
				.WithStartDate(now)
				.WithEndDate(now.AddDays(7))
				.Build();
		}

		public static Event CreateWithAmount(User user, string name, decimal amount)
		{
			var now = DateTimeOffset.UtcNow;
			return new EventBuilder()
				.WithUser(user)
				.WithName(name)
				.WithAmount(amount)
				.WithStartDate(now)
				.WithEndDate(now.AddDays(7))
				.Build();
		}

		public static Event CreateWithDateRange(User user, string name, DateTimeOffset startDate, DateTimeOffset endDate)
		{
			return new EventBuilder()
				.WithUser(user)
				.WithName(name)
				.WithStartDate(startDate)
				.WithEndDate(endDate)
				.Build();
		}

		public static Event CreateNotStarted(User user, string? name = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new EventBuilder()
				.WithUser(user)
				.WithName(name ?? "Not Started Event")
				.WithStartDate(now.AddDays(7))
				.WithEndDate(now.AddDays(14))
				.WithStatus("NotStarted")
				.Build();
		}

		public static Event CreateInProgress(User user, string? name = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new EventBuilder()
				.WithUser(user)
				.WithName(name ?? "In Progress Event")
				.WithStartDate(now.AddDays(-3))
				.WithEndDate(now.AddDays(4))
				.WithStatus("InProgress")
				.Build();
		}

		public static Event CreateCompleted(User user, string? name = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new EventBuilder()
				.WithUser(user)
				.WithName(name ?? "Completed Event")
				.WithStartDate(now.AddDays(-14))
				.WithEndDate(now.AddDays(-7))
				.WithStatus("Completed")
				.Build();
		}

		public static List<Event> CreateMany(User user, int count)
		{
			var events = new List<Event>();
			var now = DateTimeOffset.UtcNow;
			for (int i = 0; i < count; i++)
			{
				events.Add(new EventBuilder()
					.WithUser(user)
					.WithName($"Event {i}")
					.WithStartDate(now.AddDays(i))
					.WithEndDate(now.AddDays(i + 7))
					.Build());
			}
			return events;
		}
	}
}

