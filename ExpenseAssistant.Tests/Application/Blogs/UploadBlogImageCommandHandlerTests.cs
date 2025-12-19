namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class UploadBlogImageCommandHandlerTests
    {
        private static UploadBlogImageCommandHandler CreateHandler(
            Mock<ICloudinaryService>? cloudinaryMock = null
        )
        {
            cloudinaryMock ??= new Mock<ICloudinaryService>();

            var loggerMock = new Mock<ILogger<UploadBlogImageCommandHandler>>();

            return new UploadBlogImageCommandHandler(
                loggerMock.Object,
                cloudinaryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldUploadImageSuccessfully()
        {
            // Arrange
            var cloudinaryMock = new Mock<ICloudinaryService>();
            cloudinaryMock
                .Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), "temp"))
                .ReturnsAsync("https://cloudinary.com/fake-image.jpg");

            var handler = CreateHandler(cloudinaryMock);

            var stream = new MemoryStream("fake image".Select(c => (byte)c).ToArray());
            var file = new FormFile(stream, 0, stream.Length, "image", "image.jpg");

            var command = new UploadBlogImageCommand(file);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal("https://cloudinary.com/fake-image.jpg", result);
            cloudinaryMock.Verify(
                c => c.UploadImageAsync(It.IsAny<IFormFile>(), "temp"),
                Times.Once
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow500_WhenCloudinaryThrowsException()
        {
            // Arrange
            var cloudinaryMock = new Mock<ICloudinaryService>();
            cloudinaryMock
                .Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), "temp"))
                .ThrowsAsync(new Exception("Cloudinary error"));

            var handler = CreateHandler(cloudinaryMock);

            var stream = new MemoryStream("fake image".Select(c => (byte)c).ToArray());
            var file = new FormFile(stream, 0, stream.Length, "image", "image.jpg");

            var command = new UploadBlogImageCommand(file);

            // Act
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, ex.ErrorCode);
        }
    }
}
