using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Tests.Application.Events
{
    public class CompleteEventCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldCompleteEventSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var evt = new Event
            {
                Id = Guid.NewGuid(),
                Name = "Test Event",
                UserId = userId,
                Status = EventStatus.Active.ToString(),
                Amount = 100000
            };
            await context.Events.AddAsync(evt);
            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<CompleteEventCommandHandler>>();

            var handler = new CompleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new CompleteEventCommand(evt.Id);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            Assert.True(result);
            var updatedEvent = await context.Events.FindAsync(evt.Id);
            Assert.Equal(EventStatus.Completed.ToString(), updatedEvent.Status);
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

            var logger = MockingHelper.CreateMock<ILogger<CompleteEventCommandHandler>>();
            var handler = new CompleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new CompleteEventCommand(Guid.NewGuid());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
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

            var logger = MockingHelper.CreateMock<ILogger<CompleteEventCommandHandler>>();
            var handler = new CompleteEventCommandHandler(logger.Object, new UnitOfWork(context), userService.Object);

            var command = new CompleteEventCommand(Guid.NewGuid()); // Id không tồn tại

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }
    }
}
