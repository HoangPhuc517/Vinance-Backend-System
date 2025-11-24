namespace ExpenseAssistant.Tests.Application.Events
{
    public class CreateEventCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldCreateEventSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<CreateEventCommandHandler>>();

            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(m => m.Map<Event>(It.IsAny<EventRequest>()))
                  .Returns((EventRequest req) => new Event
                  {
                      Id = Guid.NewGuid(),
                      Name = req.Name,
                      StartDate = req.StartDate,
                      EndDate = req.EndDate,
                      Status = EventStatus.Active.ToString(),
                      Note = req.Note,
                      Amount = req.Amount                      
                  });

            var handler = new CreateEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object, mapper.Object);

            var request = new EventRequest
            {
                Name = "Test Event",
                StartDate = DateTimeOffset.UtcNow.AddDays(5).Date,
                EndDate = DateTimeOffset.UtcNow.AddDays(10).Date,
                Amount = 50000,
                Note = "This is a test event"
            };
            var command = new CreateEventCommand(request);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            var createdEvent = await context.Events.FindAsync(result);
            Assert.NotNull(createdEvent);
            Assert.Equal("Test Event", createdEvent.Name);
            Assert.Equal(userId, createdEvent.UserId);
            Assert.Equal(EventStatus.Active.ToString(), createdEvent.Status);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns((Guid?)null);

            var logger = MockingHelper.CreateMock<ILogger<CreateEventCommandHandler>>();
            var mapper = MockingHelper.CreateMock<IMapper>();

            var handler = new CreateEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object, mapper.Object);

            var request = new EventRequest
            {
                Name = "Test Event",
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow
            };

            var command = new CreateEventCommand(request);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }
    }
}
