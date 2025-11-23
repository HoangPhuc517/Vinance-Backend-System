namespace ExpenseAssistant.Tests.Application.Events
{
    public class UpdateEventCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldUpdateEventSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();
            var category = DefaultCategoryFactory.CreateDefault();

            var evt = new Event
            {
                Id = eventId,
                Name = "Old Event",
                UserId = userId,
                Amount = 1000,
                StartDate = DateTimeOffset.UtcNow.AddDays(-5),
                EndDate = DateTimeOffset.UtcNow.AddDays(5)
            };

            await context.Events.AddAsync(evt);

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                UserId = userId,
                CategoryId = category.Id,
                Amount = 100,
                TransactionDate = DateTimeOffset.UtcNow
            };
            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Event>()).Returns(new GenericRepository<Event>(context));
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);


            var handler = new UpdateEventCommandHandler(
                MockingHelper.CreateMock<ILogger<UpdateEventCommandHandler>>().Object,
                uowMock.Object,
                userService.Object
            );
            var command = new UpdateEventCommand(eventId, new EventRequest
            {
                Name = "Updated Event",
                Note = "Updated Note",
                Amount = 2000,
                StartDate = DateTimeOffset.UtcNow.AddDays(-3).ToOffset(TimeSpan.FromHours(7)),
                EndDate = DateTimeOffset.UtcNow.AddDays(10).ToOffset(TimeSpan.FromHours(7))
            }, isDelete: false);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            Assert.True(result);
            var updatedEvent = await context.Events.FirstAsync(e => e.Id == eventId);
            Assert.Equal("Updated Event", updatedEvent.Name);
            Assert.Equal("Updated Note", updatedEvent.Note);
            Assert.Equal(2000, updatedEvent.Amount);
            Assert.Equal(command.UpdateEventRequest.StartDate.Date, updatedEvent.StartDate.ToOffset(TimeSpan.FromHours(7)).Date);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenTransactionBeforeStartDate()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var evt = new Event
            {
                Id = eventId,
                Name = "Event",
                UserId = userId,
                Amount = 1000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(5)
            };
            await context.Events.AddAsync(evt);

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                UserId = userId,
                Amount = 100,
                TransactionDate = DateTimeOffset.UtcNow.AddDays(-1) // trước StartDate
            };
            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var handler = new UpdateEventCommandHandler(
                MockingHelper.CreateMock<ILogger<UpdateEventCommandHandler>>().Object,
                new UnitOfWork(context),
                userService.Object
            );

            var command = new UpdateEventCommand(eventId, new EventRequest
            {
                Name = "Updated Event",
                Note = "Updated Note",
                Amount = 2000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(10)
            }, isDelete: false);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageEventUpdateTime, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldDeleteTransaction_WhenIsDeleteEqualTrue()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var evt = new Event
            {
                Id = eventId,
                Name = "Event",
                UserId = userId,
                Amount = 1000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(5)
            };
            await context.Events.AddAsync(evt);

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                UserId = userId,
                Amount = 100,
                TransactionDate = DateTimeOffset.UtcNow.AddDays(-1) // trước StartDate
            };
            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Event>()).Returns(new GenericRepository<Event>(context));
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            var handler = new UpdateEventCommandHandler(
                MockingHelper.CreateMock<ILogger<UpdateEventCommandHandler>>().Object,
                uowMock.Object,
                userService.Object
            );

            var command = new UpdateEventCommand(eventId, new EventRequest
            {
                Name = "Updated Event",
                Note = "Updated Note",
                Amount = 2000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(10)
            }, isDelete: true);

            // Act & Assert
            var result = await handler.Handle(command, default);

            var transactionDel = await context.Transactions.FirstAsync(t => t.EventId == eventId);
            var updatedEvent = await context.Events.FirstAsync(e => e.Id == eventId);

            Assert.True(transactionDel.DeletedTime.HasValue);
            Assert.True(result);
            Assert.Equal("Updated Event", updatedEvent.Name);
            Assert.Equal("Updated Note", updatedEvent.Note);
            Assert.Equal(2000, updatedEvent.Amount);
            Assert.Equal(command.UpdateEventRequest.StartDate.Date, updatedEvent.StartDate.ToOffset(TimeSpan.FromHours(7)).Date);
            Assert.Equal(command.UpdateEventRequest.EndDate.Date, updatedEvent.EndDate.ToOffset(TimeSpan.FromHours(7)).Date);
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

            var handler = new UpdateEventCommandHandler(
               MockingHelper.CreateMock<ILogger<UpdateEventCommandHandler>>().Object,
               new UnitOfWork(context),
               userService.Object
           );

            var command = new UpdateEventCommand(Guid.NewGuid(), new EventRequest
            {
                Name = "Updated Event",
                Note = "Updated Note",
                Amount = 2000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(10)
            }, isDelete: false);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenEventNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var handler = new UpdateEventCommandHandler(
                MockingHelper.CreateMock<ILogger<UpdateEventCommandHandler>>().Object,
                new UnitOfWork(context),
                userService.Object
            );

            var command = new UpdateEventCommand(Guid.NewGuid(), new EventRequest
            {
                Name = "Updated Event",
                Note = "Updated Note",
                Amount = 2000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(10)
            }, isDelete: false);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }
    }
}
