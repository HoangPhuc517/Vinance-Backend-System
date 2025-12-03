namespace ExpenseAssistant.Tests.Infrastructure.Services
{
    public class CloudinaryServiceTests : BaseTest
    {
        private CloudinaryService CreateService(IOptions<CloudinaryOptions>? options = null)
        {
            if (options == null)
            {
                var cloudinaryOptions = new CloudinaryOptions
                {
                    CloudName = "test",
                    ApiKey = "test",
                    ApiSecret = "test"
                };

                var optionsMock = MockingHelper.CreateMock<IOptions<CloudinaryOptions>>();
                optionsMock.Setup(x => x.Value).Returns(cloudinaryOptions);
                options = optionsMock.Object;
            }

            var loggerMock = new Mock<ILogger<CloudinaryService>>();

            return new CloudinaryService(loggerMock.Object, options);
        }

        [Fact]
        public async Task UploadImageAsync_ShouldThrow_WhenFileIsEmpty()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(x => x.FileName).Returns("test.png");
            fileMock.Setup(x => x.Length).Returns(0);
            fileMock.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());

            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.UploadImageAsync(fileMock.Object, null));

            Assert.Equal(400, exception.ErrorCode);
            Assert.Equal("File stream is empty or invalid", exception.ErrorMessage);
        }

        [Fact]
        public async Task UploadListImageAsync_ShouldThrow_WhenListEmpty()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.UploadListImageAsync(new List<IFormFile>()));

            Assert.Equal(400, exception.ErrorCode);
            Assert.Equal("No files provided", exception.ErrorMessage);
        }

        [Fact]
        public async Task UploadAttachmentAsync_ShouldThrow_WhenFileEmpty()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(x => x.FileName).Returns("test.pdf");
            fileMock.Setup(x => x.Length).Returns(0);
            fileMock.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());

            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.UploadAttachmentAsync(fileMock.Object));

            Assert.Equal(400, exception.ErrorCode);
        }

        [Fact]
        public async Task UploadAttachmentAsync_ShouldThrow_WhenFileTooLarge()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(x => x.FileName).Returns("big.pdf");
            fileMock.Setup(x => x.Length).Returns(6 * 1024 * 1024); // > 5MB
            fileMock.Setup(x => x.OpenReadStream())
                .Returns(new MemoryStream("data"u8.ToArray()));

            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.UploadAttachmentAsync(fileMock.Object));

            Assert.Equal(400, exception.ErrorCode);
        }

        [Fact]
        public async Task UploadAttachmentAsync_ShouldThrow_WhenInvalidExtension()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(x => x.FileName).Returns("virus.exe");
            fileMock.Setup(x => x.Length).Returns(1024);
            fileMock.Setup(x => x.OpenReadStream())
                .Returns(new MemoryStream("data"u8.ToArray()));

            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.UploadAttachmentAsync(fileMock.Object));

            Assert.Equal(400, exception.ErrorCode);
        }

        [Fact]
        public void ExtractPublicId_ShouldReturnCorrectValue()
        {
            var url = "https://res.cloudinary.com/demo/image/upload/v123/temp/uploads/test.jpg";

            var result = CloudinaryService.ExtractPublicId(url);

            Assert.Equal("temp/uploads/test", result);
        }

        [Fact]
        public async Task DeleteFileAsync_ShouldThrow_WhenUrlEmpty()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<BaseException>(() =>
                service.DeleteFileAsync(""));

            Assert.Equal(400, exception.ErrorCode);
        }

        [Fact]
        public void ExtractPublicIdFromUrl_ShouldThrow_WhenInvalidUrl()
        {
            Assert.Throws<ArgumentException>(() =>
                CloudinaryService.ExtractPublicIdFromUrl("abc"));
        }

        [Fact]
        public void ExtractPublicIdFromUrl_ShouldReturnCorrectPublicId()
        {
            var url = "https://res.cloudinary.com/demo/raw/upload/v123/Vinance/AttachmentFile/test.pdf";

            var result = CloudinaryService.ExtractPublicIdFromUrl(url);

            Assert.Equal("Vinance/AttachmentFile/test.pdf", result);
        }
    }
}
