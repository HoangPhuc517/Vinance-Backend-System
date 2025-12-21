namespace ExpenseAssistant.Tests.Application.EventMembers
{
    public class ListMemberQueryHandlerTests
    {
        private static ListMemberQueryHandler CreateHandler(DatabaseContext context)
        {
            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var userId = Guid.NewGuid();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            uow.Setup(x => x.GetRepository<Event>())
               .Returns(new GenericRepository<Event>(context));

            return new ListMemberQueryHandler(
                Mock.Of<ILogger<ListMemberQueryHandler>>(),
                uow.Object,
                userService.Object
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
        public async Task Handle_ShouldThrow400_WhenEventNotFound()
        {
            await using var context = CreateDbContext();
            var handler = CreateHandler(context);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(new ListMemberQuery(Guid.NewGuid()), CancellationToken.None)
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyOwner_WhenNoMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var user = UserFactory.CreateDefault(ownerId);

            context.Users.Add(user);

            context.Events.Add(new Event
            {
                Id = eventId,
                UserId = ownerId,
                Amount = 0,
                User = user,
                EventMembers = new List<EventMember>()
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);

            var result = await handler.Handle(
                new ListMemberQuery(eventId),
                CancellationToken.None
            );

            Assert.NotNull(result.Owner);
            Assert.Equal(ownerId, result.Owner.Id);
            Assert.True(result.Members == null || result.Members.Count == 0);
        }

        [Fact]
        public async Task Handle_ShouldReturnMembers_WhenEventHasMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var owner = UserFactory.CreateDefault(ownerId);
            var members = Enumerable.Range(1, 3)
                .Select(_ => UserFactory.CreateDefault(Guid.NewGuid()))
                .ToList();

            context.Users.Add(owner);
            context.Users.AddRange(members);

            context.Events.Add(new Event
            {
                Id = eventId,
                UserId = ownerId,
                User = owner,
                Amount = 0,
                EventMembers = members.Select(m => new EventMember
                {
                    UserId = m.Id,
                    User = m,
                    EventId = eventId
                }).ToList()
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);

            var result = await handler.Handle(
                new ListMemberQuery(eventId),
                CancellationToken.None
            );

            Assert.Equal(3, result.Members.Count);
            Assert.DoesNotContain(result.Members, m => m.Id == ownerId);
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyFiveMembers_WhenMoreThanFive()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var owner = UserFactory.CreateDefault(ownerId);
            var members = Enumerable.Range(1, 10)
                .Select(_ => UserFactory.CreateDefault(Guid.NewGuid()))
                .ToList();

            context.Users.Add(owner);
            context.Users.AddRange(members);

            context.Events.Add(new Event
            {
                Id = eventId,
                UserId = ownerId,
                User = owner,
                Amount = 0,
                EventMembers = members.Select(m => new EventMember
                {
                    UserId = m.Id,
                    User = m,
                    EventId = eventId
                }).ToList()
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);

            var result = await handler.Handle(
                new ListMemberQuery(eventId),
                CancellationToken.None
            );

            Assert.Equal(5, result.Members.Count);
        }
    }
}
