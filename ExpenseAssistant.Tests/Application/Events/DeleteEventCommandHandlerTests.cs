namespace ExpenseAssistant.Tests.Application.Events
{
    public class DeleteEventCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldDeleteEvent_WhenNoTransactions()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var evt = new Event { 
                Id = Guid.NewGuid(), 
                Name = "Test Event", 
                UserId = userId, 
                Status = "Active", 
                Amount = 1000000
            };
            await context.Events.AddAsync(evt);
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<DeleteEventCommandHandler>>();

            var handler = new DeleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new DeleteEventCommand(evt.Id);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            Assert.True(result);
            var deletedEvent = await context.Events.FindAsync(evt.Id);
            Assert.True(deletedEvent?.IsDeleted);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenEventHasTransactions()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var evt = new Event { 
                Id = Guid.NewGuid(), 
                Name = "Test Event", 
                UserId = userId, 
                Status = "Active",
                Amount = 1000000
            };
            await context.Events.AddAsync(evt);
            await context.Transactions.AddAsync(
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    EventId = evt.Id, 
                    Amount = 100 
                });
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<DeleteEventCommandHandler>>();

            var handler = new DeleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new DeleteEventCommand(evt.Id);          
            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNullOrEmpty()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns((Guid?)null); // null
            var logger = MockingHelper.CreateMock<ILogger<DeleteEventCommandHandler>>();
            var handler = new DeleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new DeleteEventCommand(Guid.NewGuid());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow404_WhenEventNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<DeleteEventCommandHandler>>();
            var handler = new DeleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new DeleteEventCommand(Guid.NewGuid()); // Id không tồn tại

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
        }
    }
}
