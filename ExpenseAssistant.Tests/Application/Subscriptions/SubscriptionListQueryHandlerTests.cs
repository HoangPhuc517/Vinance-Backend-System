using ExpenseAssistant.Application.DTOs.Requests.Subscription;
using ExpenseAssistant.Application.Handlers.Subscriptions;
using ExpenseAssistant.Application.Queries.Subscriptions;
using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Tests.Testing.Builders;

namespace ExpenseAssistant.Tests.Application.Subscriptions
{
	public class SubscriptionListQueryHandlerTests : BaseTest
	{
		private SubscriptionListQueryHandler CreateHandler()
		{
			var logger = LoggerFactory.CreateLogger<SubscriptionListQueryHandler>();

			return new SubscriptionListQueryHandler(
				UnitOfWork,
				Mapper,
				logger);
		}

		[Fact]
		public async Task Handle_ShouldReturnEmptyList_WhenNoSubscriptions()
		{
			// Arrange
			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Empty(result.Items);
			Assert.Equal(0, result.TotalItems);
		}

		[Fact]
		public async Task Handle_ShouldReturnAllActiveSubscriptions_WhenIsActiveIsNull()
		{
			// Arrange
			var subscription1 = new SubscriptionBuilder()
				.WithName("Premium Plan")
				.WithPrice(100000)
				.WithIsActive(true)
				.Build();

			var subscription2 = new SubscriptionBuilder()
				.WithName("Basic Plan")
				.WithPrice(50000)
				.WithIsActive(true)
				.Build();

			var subscription3 = new SubscriptionBuilder()
				.WithName("Inactive Plan")
				.WithPrice(75000)
				.WithIsActive(false)
				.Build();

			await Context.Subscriptions.AddAsync(subscription1);
			await Context.Subscriptions.AddAsync(subscription2);
			await Context.Subscriptions.AddAsync(subscription3);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				IsActive = null,
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(3, result.TotalItems);
			Assert.Equal(3, result.Items.Count);
		}

		[Fact]
		public async Task Handle_ShouldReturnOnlyActiveSubscriptions_WhenIsActiveIsTrue()
		{
			// Arrange
			var subscription1 = new SubscriptionBuilder()
				.WithName("Premium Plan")
				.WithPrice(100000)
				.WithIsActive(true)
				.Build();

			var subscription2 = new SubscriptionBuilder()
				.WithName("Basic Plan")
				.WithPrice(50000)
				.WithIsActive(true)
				.Build();

			var subscription3 = new SubscriptionBuilder()
				.WithName("Inactive Plan")
				.WithPrice(75000)
				.WithIsActive(false)
				.Build();

			await Context.Subscriptions.AddAsync(subscription1);
			await Context.Subscriptions.AddAsync(subscription2);
			await Context.Subscriptions.AddAsync(subscription3);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				IsActive = true,
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(2, result.TotalItems);
			Assert.Equal(2, result.Items.Count);
			Assert.All(result.Items, item => Assert.True(item.IsActive));
		}

		[Fact]
		public async Task Handle_ShouldReturnOnlyInactiveSubscriptions_WhenIsActiveIsFalse()
		{
			// Arrange
			var subscription1 = new SubscriptionBuilder()
				.WithName("Premium Plan")
				.WithPrice(100000)
				.WithIsActive(true)
				.Build();

			var subscription2 = new SubscriptionBuilder()
				.WithName("Inactive Plan")
				.WithPrice(75000)
				.WithIsActive(false)
				.Build();

			await Context.Subscriptions.AddAsync(subscription1);
			await Context.Subscriptions.AddAsync(subscription2);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				IsActive = false,
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(1, result.TotalItems);
			Assert.Single(result.Items);
			Assert.False(result.Items[0].IsActive);
		}

		[Fact]
		public async Task Handle_ShouldFilterByKeyword_WhenKeywordIsProvided()
		{
			// Arrange
			var subscription1 = new SubscriptionBuilder()
				.WithName("Premium Plan")
				.WithPrice(100000)
				.WithIsActive(true)
				.Build();

			var subscription2 = new SubscriptionBuilder()
				.WithName("Basic Plan")
				.WithPrice(50000)
				.WithIsActive(true)
				.Build();

			await Context.Subscriptions.AddAsync(subscription1);
			await Context.Subscriptions.AddAsync(subscription2);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				Keyword = "Premium",
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.TotalItems >= 1);
			Assert.Contains(result.Items, item => item.Name.Contains("Premium", StringComparison.OrdinalIgnoreCase));
		}

		[Fact]
		public async Task Handle_ShouldExcludeDeletedSubscriptions()
		{
			// Arrange
			var subscription1 = new SubscriptionBuilder()
				.WithName("Active Plan")
				.WithPrice(100000)
				.WithIsActive(true)
				.Build();

			var subscription2 = new SubscriptionBuilder()
				.WithName("Deleted Plan")
				.WithPrice(50000)
				.WithIsActive(true)
				.Build();
			subscription2.DeletedTime = DateTimeOffset.UtcNow;

			await Context.Subscriptions.AddAsync(subscription1);
			await Context.Subscriptions.AddAsync(subscription2);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(1, result.TotalItems);
			Assert.Single(result.Items);
			Assert.Equal("Active Plan", result.Items[0].Name);
		}

		[Fact]
		public async Task Handle_ShouldReturnPaginatedResults()
		{
			// Arrange
			var subscriptions = new List<Subscription>();
			for (int i = 1; i <= 15; i++)
			{
				var subscription = new SubscriptionBuilder()
					.WithName($"Plan {i}")
					.WithPrice(10000 * i)
					.WithIsActive(true)
					.Build();
				subscriptions.Add(subscription);
			}

			await Context.Subscriptions.AddRangeAsync(subscriptions);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(15, result.TotalItems);
			Assert.Equal(10, result.Items.Count);
			Assert.Equal(1, result.CurrentPage);
			Assert.Equal(10, result.PageSize);
		}

		[Fact]
		public async Task Handle_ShouldReturnSecondPage_WhenPageIndexIsTwo()
		{
			// Arrange
			var subscriptions = new List<Subscription>();
			for (int i = 1; i <= 15; i++)
			{
				var subscription = new SubscriptionBuilder()
					.WithName($"Plan {i}")
					.WithPrice(10000 * i)
					.WithIsActive(true)
					.Build();
				subscriptions.Add(subscription);
			}

			await Context.Subscriptions.AddRangeAsync(subscriptions);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 2,
				PageSize = 10
			};
			var query = new SubscriptionListQuery(request);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(15, result.TotalItems);
			Assert.Equal(5, result.Items.Count);
			Assert.Equal(2, result.CurrentPage);
		}
	}
}

