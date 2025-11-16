
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class SubscriptionFactory
	{
		public static Subscription CreatePremium(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Gói Premium")
				.WithPrice(99000)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1", "Feature 2" });

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static Subscription CreatePro(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Gói Pro")
				.WithPrice(199000)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1", "Feature 2", "Feature 3" });

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static Subscription CreateBasic(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Gói Basic")
				.WithPrice(49000)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1" });

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static Subscription CreateCustom(string name, decimal price, int durationInDays, List<string>? features = null)
		{
			return new SubscriptionBuilder()
				.WithName(name)
				.WithPrice(price)
				.WithDurationInDays(durationInDays)
				.WithFeatures(features ?? new List<string>())
				.Build();
		}

		public static List<Subscription> CreateAll()
		{
			return new List<Subscription>
			{
				CreateBasic(),
				CreatePremium(),
				CreatePro()
			};
		}
	}
}

