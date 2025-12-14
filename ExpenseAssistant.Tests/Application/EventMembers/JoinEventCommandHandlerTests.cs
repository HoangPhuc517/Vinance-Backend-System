namespace ExpenseAssistant.Tests.Application.EventMembers
{
    public class JoinEventCommandHandlerTests
    {
        private JoinEventCommandHandler CreateHandler(
        DatabaseContext context,
        Guid? userId)
            {
                var uow = new UnitOfWork(context);

                var userContext = new Mock<IUserContextService>();
                userContext.Setup(x => x.GetUserId()).Returns(userId);

                var logger = Mock.Of<ILogger<JoinEventCommandHandler>>();

                return new JoinEventCommandHandler(
                    logger,
                    userContext.Object,
                    uow
                );
        }


        private static DatabaseContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DatabaseContext(options);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserNotLogin()
        {
            await using var context = CreateDbContext();
            var handler = CreateHandler(context, null);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(new JoinEventCommand(Guid.NewGuid()), CancellationToken.None)
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenEventNotFound()
        {
            await using var context = CreateDbContext();
            var handler = CreateHandler(context, Guid.NewGuid());

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(new JoinEventCommand(Guid.NewGuid()), CancellationToken.None)
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnEventId_WhenUserAlreadyMember()
        {
            await using var context = CreateDbContext();

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.Add(UserFactory.CreateDefault(userId));

            context.Events.Add(new Event
            {
                Id = eventId,
                UserId = userId,
                Amount = 0,
                EventMembers =
            {
                new EventMember
                {
                    UserId = userId,
                    EventId = eventId
                }
            }
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var result = await handler.Handle(
                new JoinEventCommand(eventId),
                CancellationToken.None
            );

            Assert.Equal(eventId, result);
            Assert.Single(context.EventMembers);
        }

        [Fact]
        public async Task Handle_ShouldAddOwnerAndUser_WhenEventHasNoMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(ownerId),
                UserFactory.CreateDefault(userId)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = ownerId
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            await handler.Handle(new JoinEventCommand(eventId), CancellationToken.None);

            var members = context.EventMembers.ToList();

            Assert.Equal(2, members.Count);
            Assert.Contains(members, m => m.UserId == ownerId);
            Assert.Contains(members, m => m.UserId == userId);
        }

        [Fact]
        public async Task Handle_ShouldAddOnlyUser_WhenEventAlreadyHasMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(ownerId),
                UserFactory.CreateDefault(userId)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                UserId = ownerId,
                Amount = 0
            });

            context.EventMembers.Add(new EventMember
            {
                UserId = ownerId,
                EventId = eventId,
                JoinDate = DateTimeOffset.UtcNow
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            await handler.Handle(
                new JoinEventCommand(eventId),
                CancellationToken.None
            );

            var members = context.EventMembers.ToList();

            Assert.Equal(2, members.Count);
            Assert.Single(members.Where(m => m.UserId == ownerId));
            Assert.Single(members.Where(m => m.UserId == userId));
        }
    }
}
