using ExpenseAssistant.Domain.Enums.Feature;
using ExpenseAssistant.Domain.ValueObjects;

namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class SubscriptionFactory
	{
		public static Subscription CreatePremium(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Premium")
				.WithPrice(99000)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1", "Feature 2" })
				.WithFeaturePermissions(new List<FeaturePermission>
				{
					new() { FeatureType = FeatureType.ManualExpenseTracking, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.OcrExpense, IsEnabled = true, MaxLimit = 20 },
					new() { FeatureType = FeatureType.BudgetLimit, IsEnabled = true, MaxLimit = 5 },
					new() { FeatureType = FeatureType.SavingsGoalLimit, IsEnabled = true, MaxLimit = 3 },
					new() { FeatureType = FeatureType.CategoryLimit, IsEnabled = true, MaxLimit = 15 }
				});

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static Subscription CreatePro(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Pro")
				.WithPrice(199000)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1", "Feature 2", "Feature 3" })
				.WithFeaturePermissions(new List<FeaturePermission>
				{
					new() { FeatureType = FeatureType.ManualExpenseTracking, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.UnlimitedOcr, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.UnlimitedBudget, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.UnlimitedSavingsGoal, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.CategoryLimit, IsEnabled = true, MaxLimit = 30 }
				});

			if (id.HasValue)
				builder.WithId(id.Value);

			return builder.Build();
		}

		public static Subscription CreateBasic(Guid? id = null)
		{
			var builder = new SubscriptionBuilder()
				.WithName("Basic")
				.WithPrice(0)
				.WithDurationInDays(30)
				.WithFeatures(new List<string> { "Feature 1" })
				.WithFeaturePermissions(new List<FeaturePermission>
				{
					new() { FeatureType = FeatureType.ManualExpenseTracking, IsEnabled = true, MaxLimit = null },
					new() { FeatureType = FeatureType.BudgetLimit, IsEnabled = true, MaxLimit = 2 },
					new() { FeatureType = FeatureType.SavingsGoalLimit, IsEnabled = true, MaxLimit = 1 },
					new() { FeatureType = FeatureType.CategoryLimit, IsEnabled = true, MaxLimit = 5 }
				});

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

