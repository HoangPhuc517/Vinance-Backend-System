
//namespace ExpenseAssistant.Tests.Presentation
//{
//	public class PaymentControllerTests : BaseTest
//	{
//		private Mock<ISender> CreateSenderMock()
//		{
//			return MockingHelper.CreateMock<ISender>();
//		}

//		private Mock<IPayOSService> CreatePayOSServiceMock()
//		{
//			return MockingHelper.CreateMock<IPayOSService>();
//		}

//		private Mock<IOptions<PaymentReturnOptions>> CreatePaymentReturnOptionsMock()
//		{
//			var options = new PaymentReturnOptions
//			{
//				SuccessUrl = "https://example.com/success",
//				CancelUrl = "https://example.com/cancel"
//			};
//			var mock = MockingHelper.CreateMock<IOptions<PaymentReturnOptions>>();
//			mock.Setup(x => x.Value).Returns(options);
//			return mock;
//		}

//		private PaymentController CreateController(
//			Mock<ISender>? senderMock = null,
//			Mock<IPayOSService>? payOSServiceMock = null,
//			Mock<IOptions<PaymentReturnOptions>>? paymentReturnOptionsMock = null)
//		{
//			senderMock ??= CreateSenderMock();
//			payOSServiceMock ??= CreatePayOSServiceMock();
//			paymentReturnOptionsMock ??= CreatePaymentReturnOptionsMock();

//			var controller = new PaymentController(
//				senderMock.Object,
//				payOSServiceMock.Object,
//				paymentReturnOptionsMock.Object);

//			// Setup HttpContext for controller
//			var httpContext = new DefaultHttpContext();
//			controller.ControllerContext = new ControllerContext
//			{
//				HttpContext = httpContext
//			};

//			return controller;
//		}

//		[Fact]
//		public async Task CheckoutSubscriptionWithPayOS_ShouldReturnPaymentLink()
//		{
//			// Arrange
//			var senderMock = CreateSenderMock();
//			var controller = CreateController(senderMock: senderMock);
//			var subscriptionId = Guid.NewGuid();
//			var expectedPaymentLink = "https://pay.payos.vn/test";

//			senderMock
//				.Setup(x => x.Send(It.IsAny<CheckoutSubscriptionWithPayOSCommand>(), It.IsAny<CancellationToken>()))
//				.ReturnsAsync(expectedPaymentLink);

//			// Act
//			var result = await controller.CheckoutSubscriptionWithPayOS(subscriptionId);

//			// Assert
//			var okResult = Assert.IsType<OkObjectResult>(result);
//			var response = okResult.Value;
//			Assert.NotNull(response);
//			var paymentLinkProperty = response.GetType().GetProperty("paymentLink");
//			Assert.NotNull(paymentLinkProperty);
//			Assert.Equal(expectedPaymentLink, paymentLinkProperty.GetValue(response));
//		}

//		[Fact]
//		public async Task CheckoutSubscriptionWithMomo_ShouldReturnPaymentUrl()
//		{
//			// Arrange
//			var senderMock = CreateSenderMock();
//			var controller = CreateController(senderMock: senderMock);
//			var subscriptionId = Guid.NewGuid();
//			var expectedPaymentUrl = "https://payment.momo.vn/test";

//			senderMock
//				.Setup(x => x.Send(It.IsAny<CheckoutSubscriptionWithMomoCommand>(), It.IsAny<CancellationToken>()))
//				.ReturnsAsync(expectedPaymentUrl);

//			// Act
//			var result = await controller.CheckoutSubscriptionWithMomo(subscriptionId);

//			// Assert
//			var okResult = Assert.IsType<OkObjectResult>(result);
//			var response = okResult.Value;
//			Assert.NotNull(response);
//			var paymentUrlProperty = response.GetType().GetProperty("paymentUrl");
//			Assert.NotNull(paymentUrlProperty);
//			Assert.Equal(expectedPaymentUrl, paymentUrlProperty.GetValue(response));
//		}

//		[Fact]
//		public async Task ConfirmWebhook_ShouldReturnMessage()
//		{
//			// Arrange
//			var payOSServiceMock = CreatePayOSServiceMock();
//			var controller = CreateController(payOSServiceMock: payOSServiceMock);
//			var webhookURL = "https://example.com/webhook";
//			var expectedMessage = "Webhook confirmed successfully";

//			payOSServiceMock
//				.Setup(x => x.ConfirmWebhook(webhookURL))
//				.ReturnsAsync(expectedMessage);

//			// Act
//			var result = await controller.ConfirmWebhook(webhookURL);

//			// Assert
//			var okResult = Assert.IsType<OkObjectResult>(result);
//			var response = okResult.Value;
//			Assert.NotNull(response);
//			var messageProperty = response.GetType().GetProperty("message");
//			Assert.NotNull(messageProperty);
//			Assert.Equal(expectedMessage, messageProperty.GetValue(response));
//		}

//		[Fact]
//		public async Task HandlePayOSWebhook_ShouldReturnResponse()
//		{
//			// Arrange
//			var senderMock = CreateSenderMock();
//			var controller = CreateController(senderMock: senderMock);
//			var webhookRequest = new PayOSWebhookRequest();
//			var expectedResponse = new HandleWebhookResponse
//			{
//				IsTestWebhook = false,
//				Message = "Thanh toán thành công!",
//				Membership = null
//			};

//			senderMock
//				.Setup(x => x.Send(It.IsAny<HandlePayOSWebhookCommand>(), It.IsAny<CancellationToken>()))
//				.ReturnsAsync(expectedResponse);

//			// Act
//			var result = await controller.HandlePayOSWebhook(webhookRequest);

//			// Assert
//			var okResult = Assert.IsType<OkObjectResult>(result);
//			Assert.Equal(expectedResponse, okResult.Value);
//		}

//		[Fact]
//		public async Task HandleMomoIpn_ShouldReturnResponse()
//		{
//			// Arrange
//			var senderMock = CreateSenderMock();
//			var controller = CreateController(senderMock: senderMock);
//			var ipnRequest = new MomoIpnRequest();
//			var expectedResponse = new HandleWebhookResponse
//			{
//				IsTestWebhook = false,
//				Message = "Thanh toán thành công",
//				Membership = null
//			};

//			senderMock
//				.Setup(x => x.Send(It.IsAny<HandleMomoIpnCommand>(), It.IsAny<CancellationToken>()))
//				.ReturnsAsync(expectedResponse);

//			// Act
//			var result = await controller.HandleMomoIpn(ipnRequest);

//			// Assert
//			var okResult = Assert.IsType<OkObjectResult>(result);
//			Assert.Equal(expectedResponse, okResult.Value);
//		}

//		[Fact]
//		public void HandleMomoReturn_ShouldRedirectToSuccessUrl_WhenResultCodeIsZero()
//		{
//			// Arrange
//			var controller = CreateController();
//			var query = new MomoReturnQuery
//			{
//				OrderId = "123456",
//				RequestId = "request123",
//				ResultCode = 0,
//				Message = "Success",
//				TransId = 789
//			};

//			// Act
//			var result = controller.HandleMomoReturn(query);

//			// Assert
//			var redirectResult = Assert.IsType<RedirectResult>(result);
//			Assert.Contains("https://example.com/success", redirectResult.Url);
//			Assert.Contains("status=success", redirectResult.Url);
//			Assert.Contains("provider=momo", redirectResult.Url);
//			Assert.Contains("resultCode=0", redirectResult.Url);
//		}

//		[Fact]
//		public void HandleMomoReturn_ShouldRedirectToCancelUrl_WhenResultCodeIsNotZero()
//		{
//			// Arrange
//			var controller = CreateController();
//			var query = new MomoReturnQuery
//			{
//				OrderId = "123456",
//				RequestId = "request123",
//				ResultCode = 1,
//				Message = "Failed",
//				TransId = 789
//			};

//			// Act
//			var result = controller.HandleMomoReturn(query);

//			// Assert
//			var redirectResult = Assert.IsType<RedirectResult>(result);
//			Assert.Contains("https://example.com/cancel", redirectResult.Url);
//			Assert.Contains("status=cancel", redirectResult.Url);
//			Assert.Contains("provider=momo", redirectResult.Url);
//			Assert.Contains("resultCode=1", redirectResult.Url);
//		}

//		[Fact]
//		public void HandleMomoReturn_ShouldThrowBaseException_WhenSuccessUrlIsNotConfigured()
//		{
//			// Arrange
//			var paymentReturnOptionsMock = MockingHelper.CreateMock<IOptions<PaymentReturnOptions>>();
//			paymentReturnOptionsMock.Setup(x => x.Value).Returns(new PaymentReturnOptions
//			{
//				SuccessUrl = string.Empty,
//				CancelUrl = "https://example.com/cancel"
//			});

//			var controller = CreateController(paymentReturnOptionsMock: paymentReturnOptionsMock);
//			var query = new MomoReturnQuery
//			{
//				ResultCode = 0
//			};

//			// Act & Assert
//			var ex = Assert.Throws<BaseException>(() => controller.HandleMomoReturn(query));
//			Assert.Equal(StatusCodes.Status500InternalServerError, ex.ErrorCode);
//			Assert.Equal("Payment return URL is not configured.", ex.ErrorMessage);
//		}

//		[Fact]
//		public void HandleMomoReturn_ShouldThrowBaseException_WhenCancelUrlIsNotConfigured()
//		{
//			// Arrange
//			var paymentReturnOptionsMock = MockingHelper.CreateMock<IOptions<PaymentReturnOptions>>();
//			paymentReturnOptionsMock.Setup(x => x.Value).Returns(new PaymentReturnOptions
//			{
//				SuccessUrl = "https://example.com/success",
//				CancelUrl = string.Empty
//			});

//			var controller = CreateController(paymentReturnOptionsMock: paymentReturnOptionsMock);
//			var query = new MomoReturnQuery
//			{
//				ResultCode = 1
//			};

//			// Act & Assert
//			var ex = Assert.Throws<BaseException>(() => controller.HandleMomoReturn(query));
//			Assert.Equal(StatusCodes.Status500InternalServerError, ex.ErrorCode);
//			Assert.Equal("Payment return URL is not configured.", ex.ErrorMessage);
//		}

//		[Fact]
//		public void HandleMomoReturn_ShouldFilterEmptyQueryParameters()
//		{
//			// Arrange
//			var controller = CreateController();
//			var query = new MomoReturnQuery
//			{
//				OrderId = "123456",
//				RequestId = null,
//				ResultCode = 0,
//				Message = null,
//				TransId = null
//			};

//			// Act
//			var result = controller.HandleMomoReturn(query);

//			// Assert
//			var redirectResult = Assert.IsType<RedirectResult>(result);
//			Assert.Contains("orderId=123456", redirectResult.Url);
//			Assert.DoesNotContain("requestId", redirectResult.Url);
//			Assert.DoesNotContain("message", redirectResult.Url);
//			Assert.DoesNotContain("transId", redirectResult.Url);
//		}
//	}
//}

