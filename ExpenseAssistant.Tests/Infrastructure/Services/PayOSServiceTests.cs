
//namespace ExpenseAssistant.Tests.Infrastructure.Services
//{
//	public class PayOSServiceTests : BaseTest
//	{
//		private PayOSService CreateService(
//			Mock<PayOS>? payOSMock = null,
//			IOptions<PayOSOptions>? payOSOptions = null,
//			IOptions<PaymentReturnOptions>? paymentReturnOptions = null)
//		{
//			payOSMock ??= MockingHelper.CreateMock<PayOS>();

//			if (payOSOptions == null)
//			{
//				var options = new PayOSOptions
//				{
//					ClientId = "test-client-id",
//					ApiKey = "test-api-key",
//					ChecksumKey = "test-checksum-key"
//				};
//				var optionsMock = MockingHelper.CreateMock<IOptions<PayOSOptions>>();
//				optionsMock.Setup(x => x.Value).Returns(options);
//				payOSOptions = optionsMock.Object;
//			}

//			if (paymentReturnOptions == null)
//			{
//				var returnOptions = new PaymentReturnOptions
//				{
//					SuccessUrl = "https://test.com/success",
//					CancelUrl = "https://test.com/cancel"
//				};
//				var returnOptionsMock = MockingHelper.CreateMock<IOptions<PaymentReturnOptions>>();
//				returnOptionsMock.Setup(x => x.Value).Returns(returnOptions);
//				paymentReturnOptions = returnOptionsMock.Object;
//			}

//			return new PayOSService(payOSMock.Object, payOSOptions, paymentReturnOptions);
//		}

//	}
//}

