using Microsoft.AspNetCore.Mvc;

namespace ExpenseAssistant.Tests.Presentation
{
    public class FcmControllerTests
    {
        private readonly Mock<ISender> _mockSender;
        private readonly FcmController _controller;

        public FcmControllerTests()
        {
            _mockSender = new Mock<ISender>();
            _controller = new FcmController(_mockSender.Object);
        }

        [Fact]
        public async Task RegisterDeviceToken_ReturnsGuid()
        {
            // Arrange
            var request = new RegisterDeviceTokenRequest
            {
                DeviceToken = "fake-token",
                DeviceType = "MyDevice"
            };
            var expectedGuid = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<RegisterDeviceTokenCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedGuid);

            // Act
            var result = await _controller.RegisterDeviceToken(request);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Guid>>(result);
            Assert.Equal(expectedGuid, actionResult.Value);
        }

        [Fact]
        public async Task UnRegisterDeviceToken_ReturnsTrue()
        {
            // Arrange
            string token = "fake-token";

            _mockSender.Setup(s => s.Send(It.IsAny<UnRegisterDeviceTokenCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            // Act
            var result = await _controller.UnRegisterDeviceToken(token);

            // Assert
            var actionResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(actionResult.Value);
        }
    }
}
