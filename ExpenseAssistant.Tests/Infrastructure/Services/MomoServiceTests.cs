
namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class MomoServiceTests : BaseTest
	{
		private MomoService CreateService(
			HttpMessageHandler? httpMessageHandler = null,
			IOptions<MomoOptions>? momoOptions = null)
		{
			httpMessageHandler ??= new HttpClientHandler();
			var httpClient = new HttpClient(httpMessageHandler);

			if (momoOptions == null)
			{
				var options = new MomoOptions
				{
					AccessKey = "test-access-key",
					SecretKey = "test-secret-key",
					PartnerCode = "TEST",
					BaseUrl = "https://test.momo.vn",
					RedirectUrl = "https://test.com/redirect",
					IpnUrl = "https://test.com/ipn",
					RequestType = "captureWallet",
					AutoCapture = true,
					Lang = "vi"
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<MomoOptions>>();
				optionsMock.Setup(x => x.Value).Returns(options);
				momoOptions = optionsMock.Object;
			}

			var logger = LoggerFactory.CreateLogger<MomoService>();

			return new MomoService(httpClient, momoOptions, logger);
		}

		[Fact]
		public async Task CreatePaymentLink_ShouldReturnPaymentUrl_WhenRequestIsValid()
		{
			// Arrange
			var orderId = "TEST123";
			var amount = 100000L;
			var orderInfo = "Test order";
			var requestId = Guid.NewGuid().ToString();
			var items = new List<MomoItem> { new MomoItem { Name = "Item 1", Quantity = 1, Price = 100000 } };

			var responseJson = JsonSerializer.Serialize(new
			{
				resultCode = 0,
				message = "Success",
				payUrl = "https://test.momo.vn/pay"
			});

			var handler = new MockHttpMessageHandler();
			handler.SetupResponse(responseJson, HttpStatusCode.OK);

			var service = CreateService(httpMessageHandler: handler);

			// Act
			var result = await service.CreatePaymentLink(orderId, amount, orderInfo, requestId, items);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(orderId, result.OrderId);
			Assert.Equal(requestId, result.RequestId);
			Assert.Contains("momo.vn", result.PaymentUrl);
		}

		[Fact]
		public async Task CreatePaymentLink_ShouldThrowBaseException_WhenResultCodeIsNotZero()
		{
			// Arrange
			var orderId = "TEST123";
			var amount = 100000L;
			var orderInfo = "Test order";
			var requestId = Guid.NewGuid().ToString();
			var items = new List<MomoItem>();

			var responseJson = JsonSerializer.Serialize(new
			{
				resultCode = 1001,
				message = "Invalid request"
			});

			var handler = new MockHttpMessageHandler();
			handler.SetupResponse(responseJson, HttpStatusCode.OK);

			var service = CreateService(httpMessageHandler: handler);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => 
				service.CreatePaymentLink(orderId, amount, orderInfo, requestId, items));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
		}
		
		[Fact]
		public void MomoService_ShouldBeCreated_WithValidOptions()
		{
			// Arrange & Act
			var service = CreateService();

			// Assert
			Assert.NotNull(service);
		}
	}
}

