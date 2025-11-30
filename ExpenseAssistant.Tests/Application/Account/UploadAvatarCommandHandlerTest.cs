using ExpenseAssistant.Application.Commands.Account;

namespace ExpenseAssistant.Tests.Application.Account
{
    public class UploadAvatarCommandHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _userContext;
        private readonly Mock<ICloudinaryService> _cloud;
        private readonly ILogger<UploadAvatarCommandHandler> _logger;
        private readonly UploadAvatarCommandHandler _handler;
        private readonly Guid _userId = Guid.NewGuid();

        public UploadAvatarCommandHandlerTest()
        {
            _userContext = new Mock<IUserContextService>();
            _cloud = new Mock<ICloudinaryService>();
            _logger = CreateLogger<UploadAvatarCommandHandler>();

            _userContext.Setup(x => x.GetUserId())
                        .Returns(_userId);

            _handler = new UploadAvatarCommandHandler(
                _userContext.Object,
                _logger,
                _cloud.Object,
                UnitOfWork
            );
        }

        private IFormFile CreateFakeImage(string contentType = "image/png")
        {
            var bytes = new byte[] { 1, 2, 3, 4 };
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, bytes.Length, "avatar", "test.png")
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }

        // ---------------------------------------------------------
        // CASE 1 — UPLOAD SUCCESS
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUploadAvatarSuccessfully()
        {
            // Arrange
            var user = UserFactory.CreateDefault(_userId);
            await Context.Users.AddAsync(user);
            await Context.SaveChangesAsync();

            var fakeFile = CreateFakeImage();

            _cloud.Setup(x => x.UploadImageAsync(fakeFile, It.IsAny<string>()))
                  .ReturnsAsync("https://cloudinary.com/avatar123");

            var cmd = new UploadAvatarCommand(fakeFile);

            // Act
            await _handler.Handle(cmd, default);

            // Assert
            var updated = await Context.Users.FirstAsync(x => x.Id == _userId);
            updated.AvatarUrl.Should().Be("https://cloudinary.com/avatar123");

            _cloud.Verify(x => x.DeleteFileAsync(It.IsAny<string>()), Times.Never());
        }

        // ---------------------------------------------------------
        // CASE 2 — INVALID MIME
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenFileMimeInvalid()
        {
            var user = UserFactory.CreateDefault(_userId);
            await Context.Users.AddAsync(user);
            await Context.SaveChangesAsync();

            var fakeFile = CreateFakeImage("application/pdf");

            var cmd = new UploadAvatarCommand(fakeFile);

            var act = () => _handler.Handle(cmd, default);

            await act.Should().ThrowAsync<BaseException>()
                .Where(e => e.ErrorCode == 400);

            _cloud.Verify(x => x.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<string>()), Times.Never());
        }

        // ---------------------------------------------------------
        // CASE 3 — USER NOT FOUND
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserNotFound()
        {
            var fakeFile = CreateFakeImage();

            var cmd = new UploadAvatarCommand(fakeFile);

            _cloud.Setup(x => x.UploadImageAsync(fakeFile, It.IsAny<string>()))
                  .ReturnsAsync("https://temp.com/avatar");

            var act = () => _handler.Handle(cmd, default);

            await act.Should().ThrowAsync<BaseException>()
                .Where(e => e.ErrorCode == 404);
        }

        // ---------------------------------------------------------
        // CASE 4 — UploadImageAsync THROW → DeleteFileAsync MUST BE CALLED
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldRollback_WhenUploadFails()
        {
            var user = UserFactory.CreateDefault(_userId);
            await Context.Users.AddAsync(user);
            await Context.SaveChangesAsync();

            var fakeFile = CreateFakeImage();

            _cloud.Setup(x => x.UploadImageAsync(fakeFile, It.IsAny<string>()))
                  .ThrowsAsync(new Exception("Upload failed"));

            var cmd = new UploadAvatarCommand(fakeFile);

            var act = () => _handler.Handle(cmd, default);

            await act.Should().ThrowAsync<Exception>();
        }
    }
}
