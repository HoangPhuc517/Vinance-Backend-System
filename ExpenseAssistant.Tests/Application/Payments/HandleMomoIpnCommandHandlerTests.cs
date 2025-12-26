//using ExpenseAssistant.Application.Commands.Payments;
//using ExpenseAssistant.Application.DTOs.Requests.Momo;
//using ExpenseAssistant.Application.DTOs.Requests.PayOS;
//using ExpenseAssistant.Application.DTOs.Responses.Momo;
//using ExpenseAssistant.Application.Handlers.Payments;
//using Microsoft.Extensions.Caching.Memory;

//namespace ExpenseAssistant.Tests.Application.Payments
//{
//	public class HandleMomoIpnCommandHandlerTests : BaseTest
//	{
//		private HandleMomoIpnCommandHandler CreateHandler(
//			Mock<IMomoService>? momoServiceMock = null,
//			IMemoryCache? memoryCache = null)
//		{
//			momoServiceMock ??= MockingHelper.CreateMock<IMomoService>();
//			memoryCache ??= new MemoryCache(new MemoryCacheOptions());

//			var logger = LoggerFactory.CreateLogger<HandleMomoIpnCommandHandler>();

//			return new HandleMomoIpnCommandHandler(
//				momoServiceMock.Object,
//				UnitOfWork,
//				memoryCache,
//				logger);
//		}

//		[Fact]
//		public async Task Handle_ShouldReturnFailureResponse_WhenResultCodeIsNotZero()
//		{
//			// Arrange
//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = "123456",
//				ResultCode = 1,
//				Message = "Payment failed"
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var handler = CreateHandler(momoServiceMock: momoServiceMock);
//			var command = new HandleMomoIpnCommand(ipnRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.False(result.IsTestWebhook);
//			Assert.Contains("Thanh toán không thành công", result.Message);
//			Assert.Null(result.Membership);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenCacheNotFound()
//		{
//			// Arrange
//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = "123456",
//				ResultCode = 0,
//				Message = "Success"
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());

//			var handler = CreateHandler(
//				momoServiceMock: momoServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandleMomoIpnCommand(ipnRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
//			Assert.Contains("Không tìm thấy thông tin", ex.ErrorMessage?.ToString() ?? "");
//		}

//		[Fact]
//		public async Task Handle_ShouldReturnExistingMembership_WhenMembershipExists()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var subscriptionId = Guid.NewGuid();
//			var orderId = "123456";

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

//			var existingMembership = new Membership
//			{
//				Id = Guid.NewGuid(),
//				UserId = userId,
//				SubscriptionId = subscriptionId,
//				StartDate = DateTimeOffset.UtcNow.AddMinutes(-2),
//				EndDate = DateTimeOffset.UtcNow.AddDays(30),
//				Source = "Momo",
//				CreatedTime = DateTimeOffset.UtcNow.AddMinutes(-2)
//			};

//			await Context.Users.AddAsync(user);
//			await Context.Subscriptions.AddAsync(subscription);
//			await Context.Memberships.AddAsync(existingMembership);
//			await Context.SaveChangesAsync();

//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = orderId,
//				ResultCode = 0,
//				Message = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"momo_payment_order_{orderId}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				momoServiceMock: momoServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandleMomoIpnCommand(ipnRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.False(result.IsTestWebhook);
//			Assert.NotNull(result.Membership);
//			Assert.Equal(existingMembership.Id, result.Membership.Id);
//			Assert.Contains("chưa đến hạn", result.Message);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenSubscriptionNotFound()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var subscriptionId = Guid.NewGuid();
//			var orderId = "123456";

//			var user = UserFactory.CreateDefault();
//			user.Id = userId;

//			await Context.Users.AddAsync(user);
//			await Context.SaveChangesAsync();

//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = orderId,
//				ResultCode = 0,
//				Message = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"momo_payment_order_{orderId}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				momoServiceMock: momoServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandleMomoIpnCommand(ipnRequest);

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
//			var orderId = "123456";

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

//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = orderId,
//				ResultCode = 0,
//				Message = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"momo_payment_order_{orderId}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				momoServiceMock: momoServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandleMomoIpnCommand(ipnRequest);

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
//			var orderId = "123456";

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

//			var ipnRequest = new MomoIpnRequest();
//			var verifiedData = new VerifiedMomoIpnData
//			{
//				OrderId = orderId,
//				ResultCode = 0,
//				Message = "Success"
//			};

//			var mapping = new PaymentOrderMapping
//			{
//				UserId = userId,
//				SubscriptionId = subscriptionId
//			};

//			var momoServiceMock = MockingHelper.CreateMock<IMomoService>();
//			momoServiceMock
//				.Setup(x => x.VerifyIpnCallback(It.IsAny<MomoIpnRequest>()))
//				.ReturnsAsync(verifiedData);

//			var memoryCache = new MemoryCache(new MemoryCacheOptions());
//			var cacheKey = $"momo_payment_order_{orderId}";
//			memoryCache.Set(cacheKey, mapping);

//			var handler = CreateHandler(
//				momoServiceMock: momoServiceMock,
//				memoryCache: memoryCache);
//			var command = new HandleMomoIpnCommand(ipnRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.False(result.IsTestWebhook);
//			Assert.NotNull(result.Membership);
//			Assert.Equal(userId, result.Membership.UserId);
//			Assert.Equal(subscriptionId, result.Membership.SubscriptionId);
//			Assert.Equal("Momo", result.Membership.Source);
//			Assert.Equal("Thanh toán thành công", result.Message);

//			// Verify membership was saved
//			var savedMembership = await Context.Memberships
//				.FirstOrDefaultAsync(m => m.Id == result.Membership.Id);
//			Assert.NotNull(savedMembership);
//		}
//	}
//}

