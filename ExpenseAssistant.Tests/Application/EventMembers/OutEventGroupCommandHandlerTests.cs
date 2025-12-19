namespace ExpenseAssistant.Tests.Application.EventMembers
{
    public class OutEventGroupCommandHandlerTests
    {
        private static DatabaseContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DatabaseContext(options);
        }

        private static OutEventGroupCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId
        )
        {
            var uow = MockingHelper.CreateMock<IUnitOfWork>();

            uow.Setup(x => x.GetRepository<Event>())
                .Returns(new GenericRepository<Event>(context));

            uow.Setup(x => x.GetRepository<EventMember>())
                .Returns(new GenericRepository<EventMember>(context));

            uow.Setup(x => x.SaveAsync())
                .Returns(Task.CompletedTask);

            var userContext = Mock.Of<IUserContextService>(
                u => u.GetUserId() == userId
            );

            return new OutEventGroupCommandHandler(
                Mock.Of<ILogger<OutEventGroupCommandHandler>>(),
                uow.Object,
                userContext
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserNotLoggedIn()
        {
            await using var context = CreateDbContext();

            var handler = CreateHandler(context, null);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new OutEventGroupCommand(Guid.NewGuid()),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenEventNotFound()
        {
            await using var context = CreateDbContext();

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new OutEventGroupCommand(Guid.NewGuid()),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenUserIsNotMember()
        {
            await using var context = CreateDbContext();

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.Add(UserFactory.CreateDefault(userId));
            context.Events.Add(new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = Guid.NewGuid()
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new OutEventGroupCommand(eventId),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldSoftDeleteEventMember_WhenValid()
        {
            await using var context = CreateDbContext();

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.Add(UserFactory.CreateDefault(userId));

            var eventEntity = new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = Guid.NewGuid()
            };

            context.Events.Add(eventEntity);

            var eventMember = new EventMember
            {
                EventId = eventId,
                UserId = userId
            };

            context.EventMembers.Add(eventMember);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var result = await handler.Handle(
                new OutEventGroupCommand(eventId),
                CancellationToken.None
            );

            Assert.True(result);

            var updatedMember = await context.EventMembers.FirstAsync();
            Assert.NotNull(updatedMember.DeletedTime);
            Assert.True(updatedMember.IsDeleted);
        }
    }
}
