using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;
using ExpenseAssistant.Application.Handlers.Payments;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Tests.Application.Payments
{
	public class CheckoutSubscriptionWithPayOSCommandHandlerTests : BaseTest
	{
		private CheckoutSubscriptionWithPayOSCommandHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null,
			Mock<IPayOSService>? payOSServiceMock = null,
			Mock<IMemoryCache>? memoryCacheMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();
			payOSServiceMock ??= MockingHelper.CreateMock<IPayOSService>();
			memoryCacheMock ??= MockingHelper.CreateMock<IMemoryCache>();

			return new CheckoutSubscriptionWithPayOSCommandHandler(
				UnitOfWork,
				userContextServiceMock.Object,
				payOSServiceMock.Object,
				memoryCacheMock.Object);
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
			var command = new CheckoutSubscriptionWithPayOSCommand(subscriptionId);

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
			var command = new CheckoutSubscriptionWithPayOSCommand(subscription.Id);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Gói đăng ký không còn hoạt động.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnPaymentLink_WhenRequestIsValid()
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

			var paymentLink = "https://pay.payos.vn/test";
			var orderCode = 123456;
			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
			payOSServiceMock
				.Setup(x => x.CreatePaymentLink(
					It.IsAny<string>(),
					It.IsAny<int>(),
					It.IsAny<int>(),
					It.IsAny<string>()))
				.ReturnsAsync(new CreatePaymentLinkResponse
				{
					OrderCode = orderCode,
					PaymentLink = paymentLink
				});

			var memoryCacheMock = MockingHelper.CreateMock<IMemoryCache>();
			var cacheEntryMock = new Mock<ICacheEntry>();
			memoryCacheMock
				.Setup(x => x.CreateEntry(It.IsAny<object>()))
				.Returns(cacheEntryMock.Object);

			var handler = CreateHandler(
				userContextServiceMock: userContextServiceMock,
				payOSServiceMock: payOSServiceMock,
				memoryCacheMock: memoryCacheMock);
			var command = new CheckoutSubscriptionWithPayOSCommand(subscription.Id);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.Equal(paymentLink, result);
			payOSServiceMock.VerifyCalled(
				x => x.CreatePaymentLink(
					It.Is<string>(s => s == subscription.Name),
					It.Is<int>(q => q == 1),
					It.Is<int>(p => p == 100000),
					It.IsAny<string>()),
				Times.Once());
		}
	}
}

