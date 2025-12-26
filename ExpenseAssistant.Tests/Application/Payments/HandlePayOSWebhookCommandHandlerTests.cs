//using ExpenseAssistant.Application.Handlers.Payments;
//using Microsoft.Extensions.Caching.Memory;

//namespace ExpenseAssistant.Tests.Application.Payments
//{
//	public class HandlePayOSWebhookCommandHandlerTests : BaseTest
//	{
//		private HandlePayOSWebhookCommandHandler CreateHandler(
//			Mock<IPayOSService>? payOSServiceMock = null,
//			IMemoryCache? memoryCache = null)
//		{
//			payOSServiceMock ??= MockingHelper.CreateMock<IPayOSService>();
//			memoryCache ??= new MemoryCache(new MemoryCacheOptions());

//			var logger = LoggerFactory.CreateLogger<HandlePayOSWebhookCommandHandler>();

//			return new HandlePayOSWebhookCommandHandler(
//				payOSServiceMock.Object,
//				UnitOfWork,
//				memoryCache,
//				logger);
//		}

//		[Fact]
//		public async Task Handle_ShouldReturnTestWebhook_WhenOrderCodeIsTestCode()
//		{
//			// Arrange
//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = 123, // PAYOS_TEST_ORDER_CODE
//				Code = "00",
//				Desc = "Success"
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var handler = CreateHandler(payOSServiceMock: payOSServiceMock);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.True(result.IsTestWebhook);
//			Assert.Equal("Webhook test received successfully", result.Message);
//			Assert.Null(result.Membership);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenCodeIsNotSuccess()
//		{
//			// Arrange
//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = 456,
//				Code = "01",
//				Desc = "Payment failed"
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var handler = CreateHandler(payOSServiceMock: payOSServiceMock);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
//			Assert.Equal("Thanh toán không thành công", ex.ErrorMessage);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenCacheNotFound()
//		{
//			// Arrange
//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = 456,
//				Code = "00",
//				Desc = "Success"
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());

//			var handler = CreateHandler(
//				payOSServiceMock: payOSServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
//			Assert.Equal("Không tìm thấy thông tin thanh toán.", ex.ErrorMessage);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenSubscriptionNotFound()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var subscriptionId = Guid.NewGuid();
//			var orderCode = 456L;

//			var user = UserFactory.CreateDefault();
//			user.Id = userId;

//			await Context.Users.AddAsync(user);
//			await Context.SaveChangesAsync();

//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = orderCode,
//				Code = "00",
//				Desc = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"payment_order_{orderCode}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				payOSServiceMock: payOSServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
//			Assert.Equal("Gói đăng ký không tồn tại.", ex.ErrorMessage);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenUserNotFound()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var subscriptionId = Guid.NewGuid();
//			var orderCode = 456L;

//			var subscription = new Subscription
//			{
//				Id = subscriptionId,
//				Name = "Test Subscription",
//				Price = 100000,
//				DurationInDays = 30,
//				IsActive = true
//			};

//			await Context.Subscriptions.AddAsync(subscription);
//			await Context.SaveChangesAsync();

//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = orderCode,
//				Code = "00",
//				Desc = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"payment_order_{orderCode}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				payOSServiceMock: payOSServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
//			Assert.Equal("Người dùng không tồn tại.", ex.ErrorMessage);
//		}

//		[Fact]
//		public async Task Handle_ShouldCreateMembership_WhenRequestIsValid()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var subscriptionId = Guid.NewGuid();
//			var orderCode = 456L;

//			var user = UserFactory.CreateDefault();
//			user.Id = userId;

//			var subscription = new Subscription
//			{
//				Id = subscriptionId,
//				Name = "Test Subscription",
//				Price = 100000,
//				DurationInDays = 30,
//				IsActive = true
//			};

//			await Context.Users.AddAsync(user);
//			await Context.Subscriptions.AddAsync(subscription);
//			await Context.SaveChangesAsync();

//			var webhookRequest = new PayOSWebhookRequest();
//			var verifiedData = new VerifiedWebhookData
//			{
//				OrderCode = orderCode,
//				Code = "00",
//				Desc = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var payOSServiceMock = MockingHelper.CreateMock<IPayOSService>();
//			payOSServiceMock
//				.Setup(x => x.VerifyWebhook(It.IsAny<PayOSWebhookRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"payment_order_{orderCode}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				payOSServiceMock: payOSServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandlePayOSWebhookCommand(webhookRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.False(result.IsTestWebhook);
//			Assert.NotNull(result.Membership);
//			Assert.Equal(userId, result.Membership.UserId);
//			Assert.Equal(subscriptionId, result.Membership.SubscriptionId);
//			Assert.Equal("PayOS", result.Membership.Source);
//			Assert.Equal("Thanh toán thành công!", result.Message);

//			// Verify membership was saved
//			var savedMembership = await Context.Memberships
//				.FirstOrDefaultAsync(m => m.Id == result.Membership.Id);
//			Assert.NotNull(savedMembership);
//		}
//	}
//}

