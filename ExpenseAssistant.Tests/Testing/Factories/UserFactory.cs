
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class UserFactory
	{
		public static User CreateDefault(Guid? id = null)
		{
			var builder = new UserBuilder()
				.WithEmail("test@example.com")
				.WithFullName("Test User")
				.WithBalance(1000000);

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static List<User> CreateMany(int count)
		{
			var users = new List<User>();
			for (int i = 0; i < count; i++)
			{
				users.Add(new UserBuilder()
					.WithEmail($"user{i}@example.com")
					.WithFullName($"User {i}")
					.Build());
			}
			return users;
		}
	}
}

