namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class CreateAdvertiseCommandHandlerTests : BaseTest
    {
        private static CreateAdvertiseCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId,
            Mock<ICloudinaryService>? cloudinaryMock = null
        )
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Advertise>()).Returns(new GenericRepository<Advertise>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(userId);

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<Advertise>(It.IsAny<CreateAdvertiseRequest>()))
                .Returns((CreateAdvertiseRequest req) => new Advertise
                {
                    Title = req.Title,
                    Description = req.Description,
                    StartDate = req.StartDate,
                    ClickCount = 0,
                    ImageUrl = "https://fakeurl.com/image.jpg",
                    RedirectUrl = req.RedirectUrl,
                    EndDate = req.EndDate
                    
                });

            cloudinaryMock ??= new Mock<ICloudinaryService>();
            cloudinaryMock.Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), null))
                .ReturnsAsync("https://fakeurl.com/image.jpg");

            return new CreateAdvertiseCommandHandler(
                Mock.Of<ILogger<CreateAdvertiseCommandHandler>>(),
                userContextMock.Object,
                uowMock.Object,
                mapperMock.Object,
                cloudinaryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateAdvertise_WhenValidRequest()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");
            var request = new CreateAdvertiseCommand
            (
                new CreateAdvertiseRequest
                {
                    Title = "Test Ad",
                    Description = "Description",
                    StartDate = DateTimeOffset.UtcNow,
                    EndDate = DateTimeOffset.UtcNow.AddMonths(1),
                    RedirectUrl = "https://link.com",
                    ImageUrl = file
                }
            );

            var resultId = await handler.Handle(request, CancellationToken.None);

            var ad = await context.Advertises.FindAsync(resultId);

            Assert.NotNull(ad);
            Assert.Equal("Test Ad", ad.Title);
            Assert.Equal("Description", ad.Description);
            Assert.Equal("https://fakeurl.com/image.jpg", ad.ImageUrl);
            Assert.Equal(userId.ToString(), ad.CreatedBy);
        }

        [Fact]
        public async Task Handle_ShouldSetStatusNotStarted_WhenStartDateInFuture()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");
            var request = new CreateAdvertiseCommand
            (
                new CreateAdvertiseRequest
                {
                    Title = "Future Ad",
                    Description = "Future Description",
                    StartDate = DateTimeOffset.UtcNow.AddDays(5),
                    EndDate = DateTimeOffset.UtcNow.AddMonths(1),
                    RedirectUrl = "https://link.com",
                    ImageUrl = file
                }
            );

            var resultId = await handler.Handle(request, CancellationToken.None);

            var ad = await context.Advertises.FindAsync(resultId);

            Assert.NotNull(ad);
            Assert.Equal(BudgetStatus.NotStarted.ToString(), ad.Status);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdIsNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");
            var request = new CreateAdvertiseCommand
            (
                new CreateAdvertiseRequest
                {
                    Title = "Test Ad",
                    Description = "Description",
                    StartDate = DateTimeOffset.UtcNow,
                    EndDate = DateTimeOffset.UtcNow.AddMonths(1),
                    RedirectUrl = "https://link.com",
                    ImageUrl = file
                }
            );

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(request, CancellationToken.None));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldSetStatusActive_WhenStartDateIsNowOrPast()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");

            var request = new CreateAdvertiseCommand
            (
                new CreateAdvertiseRequest
                {
                    Title = "Test Ad",
                    Description = "Active Description",
                    StartDate = DateTimeOffset.UtcNow.AddMinutes(-1),
                    EndDate = DateTimeOffset.UtcNow.AddMonths(1),
                    RedirectUrl = "https://link.com",
                    ImageUrl = file
                }
            );

            var resultId = await handler.Handle(request, CancellationToken.None);
            var ad = await context.Advertises.FindAsync(resultId);

            Assert.NotNull(ad);
            Assert.Equal(BudgetStatus.Active.ToString(), ad.Status);
        }
    }
}
