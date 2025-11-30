namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class SMSServiceTests : BaseTest
	{
		private SMSService CreateService(IOptions<SpeedSMSOptions>? options = null)
		{
			if (options == null)
			{
				var speedSMSOptions = new SpeedSMSOptions
				{
					RootURL = "https://api.speedsms.vn/index.php",
					AccessToken = "test-token",
					Type = 5,
					SenderID = "TEST"
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<SpeedSMSOptions>>();
				optionsMock.Setup(x => x.Value).Returns(speedSMSOptions);
				options = optionsMock.Object;
			}

			return new SMSService(options);
		}

		[Fact]
		public void SMSService_ShouldBeCreated_WithValidOptions()
		{
			// Arrange & Act
			var service = CreateService();

			// Assert
			Assert.NotNull(service);
		}

	}
}

