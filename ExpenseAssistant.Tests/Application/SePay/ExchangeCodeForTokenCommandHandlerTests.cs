using ExpenseAssistant.Application.Commands.SePay;
using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;
using ExpenseAssistant.Application.Handlers.SePay;
using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Tests.Application.SePay
{
	public class ExchangeCodeForTokenCommandHandlerTests : BaseTest
	{
		private ExchangeCodeForTokenCommandHandler CreateHandler(
			Mock<ISePayService>? sePayServiceMock = null,
			IOptions<SePayOptions>? sePayOptions = null)
		{
			sePayServiceMock ??= MockingHelper.CreateMock<ISePayService>();

			if (sePayOptions == null)
			{
				var options = new SePayOptions
				{
					CallbackDeepLinkUrl = "myapp://callback"
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<SePayOptions>>();
				optionsMock.Setup(x => x.Value).Returns(options);
				sePayOptions = optionsMock.Object;
			}

			var logger = LoggerFactory.CreateLogger<ExchangeCodeForTokenCommandHandler>();

			return new ExchangeCodeForTokenCommandHandler(
				sePayServiceMock.Object,
				logger,
				sePayOptions);
		}

		[Fact]
		public async Task Handle_ShouldReturnRedirectUrl_WhenCodeIsValid()
		{
			// Arrange
			var sePayServiceMock = MockingHelper.CreateMock<ISePayService>();
			var code = "test_code";
			var state = "test_state";

			var tokenResponse = new SePayTokenResponse
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				ExpiresIn = 3600
			};

			sePayServiceMock
				.Setup(x => x.ExchangeCodeForTokenAsync(It.Is<SePayTokenRequest>(r => r.Code == code && r.State == state)))
				.ReturnsAsync(tokenResponse);

			var handler = CreateHandler(sePayServiceMock: sePayServiceMock);
			var command = new ExchangeCodeForTokenCommand(code, state);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Contains("myapp://callback", result);
			Assert.Contains("token=", result);
		}

		[Fact]
		public async Task Handle_ShouldUseEmptyState_WhenStateIsNull()
		{
			// Arrange
			var sePayServiceMock = MockingHelper.CreateMock<ISePayService>();
			var code = "test_code";

			var tokenResponse = new SePayTokenResponse
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				ExpiresIn = 3600
			};

			sePayServiceMock
				.Setup(x => x.ExchangeCodeForTokenAsync(It.Is<SePayTokenRequest>(r => r.Code == code && r.State == string.Empty)))
				.ReturnsAsync(tokenResponse);

			var handler = CreateHandler(sePayServiceMock: sePayServiceMock);
			var command = new ExchangeCodeForTokenCommand(code, null);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Contains("myapp://callback", result);
		}
	}
}

