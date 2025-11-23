namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class UpdateAdvertiseCommandHandlerTests : BaseTest
    {
        private static UpdateAdvertiseCommandHandler CreateHandler(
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

            cloudinaryMock ??= new Mock<ICloudinaryService>();
            cloudinaryMock.Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), null))
                .ReturnsAsync("https://fakeurl.com/image.jpg");

            return new UpdateAdvertiseCommandHandler(
                Mock.Of<ILogger<UpdateAdvertiseCommandHandler>>(),
                userContextMock.Object,
                uowMock.Object,
                cloudinaryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldUpdateAdvertise_WhenValidRequest()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var userId = Guid.NewGuid();

            var ad = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Old Title",
                Description = "Old Desc",
                StartDate = DateTimeOffset.UtcNow.AddDays(-1),
                EndDate = DateTimeOffset.UtcNow.AddDays(1),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.Active.ToString()
            };
            await context.Advertises.AddAsync(ad);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");
            var updateRequest = new UpdateAdvertiseRequest
            {
                Title = "New Title",
                Description = "New Desc",
                StartDate = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)),
                EndDate = DateTimeOffset.UtcNow.AddDays(2).ToOffset(TimeSpan.FromHours(7)),
                RedirectUrl = "http://new.com",
                ImageUrl = file
            };

            var command = new UpdateAdvertiseCommand(ad.Id, updateRequest);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);

            var updatedAd = await context.Advertises.FindAsync(ad.Id);
            Assert.Equal("New Title", updatedAd?.Title);
            Assert.Equal("New Desc", updatedAd?.Description);
            Assert.Equal(updateRequest.StartDate.Date, updatedAd?.StartDate.ToOffset(TimeSpan.FromHours(7)).Date);
            Assert.Equal(updateRequest.EndDate.Date, updatedAd?.EndDate.ToOffset(TimeSpan.FromHours(7)).Date);
            Assert.Equal("http://new.com", updatedAd?.RedirectUrl);
            Assert.Equal("https://fakeurl.com/image.jpg", updatedAd?.ImageUrl);
            Assert.Equal(AdvertiseStatus.Active.ToString(), updatedAd?.Status);
        }

        [Fact]
        public async Task Handle_ShouldSetStatusNotStarted_WhenStartDateInFuture()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var userId = Guid.NewGuid();

            var ad = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Old",
                Description = "Test",
                StartDate = DateTimeOffset.UtcNow.AddDays(-1),
                EndDate = DateTimeOffset.UtcNow.AddMonths(1),
                Status = AdvertiseStatus.Active.ToString(),
                ImageUrl = "https://fakeurl.com/image.jpg",
                RedirectUrl = "http://old.com",

            };
            await context.Advertises.AddAsync(ad);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var command = new UpdateAdvertiseCommand(ad.Id,
                new UpdateAdvertiseRequest
                {
                    Title = "Updated",
                    StartDate = DateTimeOffset.UtcNow.AddDays(5),
                    EndDate = DateTimeOffset.UtcNow.AddDays(6)
                }
            );

            var result = await handler.Handle(command, CancellationToken.None);

            var updatedAd = await context.Advertises.FindAsync(ad.Id);
            Assert.True(result);
            Assert.Equal(AdvertiseStatus.NotStarted.ToString(), updatedAd?.Status);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdIsNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var handler = CreateHandler(context, null);

            var command = new UpdateAdvertiseCommand(Guid.NewGuid(),
                new UpdateAdvertiseRequest
                {
                    Title = "Title"
                }
            );

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenAdvertiseNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            var command = new UpdateAdvertiseCommand(Guid.NewGuid(),
                new UpdateAdvertiseRequest
                {
                    Title = "Title"
                }
            );

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }
    }
}
