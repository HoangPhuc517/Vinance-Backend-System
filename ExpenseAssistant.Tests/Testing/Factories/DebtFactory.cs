
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class DebtFactory
	{
		public static Debt CreateDefault(User user, string type = "Borrow", decimal? amount = null)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType(type)
				.WithAmount(amount ?? 1000000)
				.WithIsPaid(false)
				.Build();
		}

		public static Debt CreateBorrow(User user, decimal? amount = null, string? owner = null)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType("Borrow")
				.WithOwner(owner ?? "Test Owner")
				.WithAmount(amount ?? 1000000)
				.WithIsPaid(false)
				.Build();
		}

		public static Debt CreateOwe(User user, decimal? amount = null, string? owner = null)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType("Owe")
				.WithOwner(owner ?? "Test Owner")
				.WithAmount(amount ?? 1000000)
				.WithIsPaid(false)
				.Build();
		}

		public static Debt CreatePaid(User user, string type = "Borrow", decimal? amount = null)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType(type)
				.WithAmount(amount ?? 1000000)
				.WithRemain(0)
				.WithIsPaid(true)
				.Build();
		}

		public static Debt CreateWithEstimateDate(User user, string type, DateTimeOffset estimateDate, decimal? amount = null)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType(type)
				.WithAmount(amount ?? 1000000)
				.WithEstimateDate(estimateDate)
				.WithIsPaid(false)
				.Build();
		}

		public static Debt CreateWithRemain(User user, string type, decimal amount, decimal remain)
		{
			return new DebtBuilder()
				.WithUser(user)
				.WithType(type)
				.WithAmount(amount)
				.WithRemain(remain)
				.WithIsPaid(remain == 0)
				.Build();
		}

		public static List<Debt> CreateMany(User user, int count, string type = "Borrow")
		{
			var debts = new List<Debt>();
			for (int i = 0; i < count; i++)
			{
				debts.Add(new DebtBuilder()
					.WithUser(user)
					.WithType(type)
					.WithOwner($"Owner {i}")
					.WithAmount(1000000 + (i * 100000))
					.WithIsPaid(i % 2 == 0)
					.Build());
			}
			return debts;
		}
	}
}

