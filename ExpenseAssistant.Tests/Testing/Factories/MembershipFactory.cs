namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class MembershipFactory
	{
		public static Membership Create(User user, Subscription subscription, DateTimeOffset? createdTime = null, bool isActive = true)
		{
			var builder = new MembershipBuilder()
				.WithUser(user)
				.WithSubscription(subscription)
				.WithSource("Momo")
				.WithIsActive(isActive);

			if (createdTime.HasValue)
				builder.WithCreatedTime(createdTime.Value);

			return builder.Build();
		}

		public static List<Membership> CreateMany(User user, Subscription subscription, int count, DateTimeOffset? startDate = null)
		{
			var memberships = new List<Membership>();
			var baseDate = startDate ?? DateTimeOffset.UtcNow;

			for (int i = 0; i < count; i++)
			{
				memberships.Add(new MembershipBuilder()
					.WithUser(user)
					.WithSubscription(subscription)
					.WithCreatedTime(baseDate.AddDays(i))
					.WithSource(i % 2 == 0 ? "Momo" : "PayOS")
					.Build());
			}
			return memberships;
		}
	}
}

