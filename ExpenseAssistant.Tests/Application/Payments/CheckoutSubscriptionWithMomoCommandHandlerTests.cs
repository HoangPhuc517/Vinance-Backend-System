using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Responses.Momo;
using ExpenseAssistant.Application.Handlers.Payments;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Tests.Application.Payments
{
	public class CheckoutSubscriptionWithMomoCommandHandlerTests : BaseTest
	{
		private CheckoutSubscriptionWithMomoCommandHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null,
			Mock<IMomoService>? momoServiceMock = null,
			Mock<IMemoryCache>? memoryCacheMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();
			momoServiceMock ??= MockingHelper.CreateMock<IMomoService>();
			memoryCacheMock ??= MockingHelper.CreateMock<IMemoryCache>();

			var logger = LoggerFactory.CreateLogger<CheckoutSubscriptionWithMomoCommandHandler>();

			return new CheckoutSubscriptionWithMomoCommandHandler(
				UnitOfWork,
				userContextServiceMock.Object,
				momoServiceMock.Object,
				memoryCacheMock.Object,
				logger);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSubscriptionNotFound()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var subscriptionId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var command = new CheckoutSubscriptionWithMomoCommand(subscriptionId);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Gói đăng ký không tồn tại.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSubscriptionIsInactive()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var subscription = new Subscription
			{
				Id = Guid.NewGuid(),
				Name = "Test Subscription",
				Price = 100000,
				DurationInDays = 30,
				IsActive = false
			};

			await Context.Subscriptions.AddAsync(subscription);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var command = new CheckoutSubscriptionWithMomoCommand(subscription.Id);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Gói đăng ký không còn hoạt động.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnPaymentUrl_WhenRequestIsValid()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var subscription = new Subscription
			{
				Id = Guid.NewGuid(),
				Name = "Test Subscription",
				Price = 100000,
				DurationInDays = 30,
				IsActive = true
			};

			await Context.Subscriptions.AddAsync(subscription);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var paymentUrl = "https://payment.momo.vn/test";
			var orderId = "1234567890";
			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
			momoServiceMock
				.Setup(x => x.CreatePaymentLink(
					It.IsAny<string>(),
					It.IsAny<long>(),
					It.IsAny<string>(),
					It.IsAny<string>(),
					It.IsAny<List<MomoItem>>()))
				.ReturnsAsync(new CreateMomoPaymentLinkResponse
				{
					OrderId = orderId,
					PaymentUrl = paymentUrl
				});

			var memoryCacheMock = MockingHelper.CreateMock<IMemoryCache>();
			var cacheEntryMock = new Mock<ICacheEntry>();
			memoryCacheMock
				.Setup(x => x.CreateEntry(It.IsAny<object>()))
				.Returns(cacheEntryMock.Object);

			var handler = CreateHandler(
				userContextServiceMock: userContextServiceMock,
				momoServiceMock: momoServiceMock,
				memoryCacheMock: memoryCacheMock);
			var command = new CheckoutSubscriptionWithMomoCommand(subscription.Id);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.Equal(paymentUrl, result);
			momoServiceMock.VerifyCalled(
				x => x.CreatePaymentLink(
					It.IsAny<string>(),
					It.Is<long>(a => a == 100000),
					It.Is<string>(s => s == subscription.Name),
					It.IsAny<string>(),
					It.IsAny<List<MomoItem>>()),
				Times.Once());
		}
	}
}

