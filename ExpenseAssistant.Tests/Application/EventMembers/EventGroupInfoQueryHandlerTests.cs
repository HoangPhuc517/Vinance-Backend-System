namespace ExpenseAssistant.Tests.Application.EventMembers
{
    public class EventGroupInfoQueryHandlerTests
    {
        private static EventGroupInfoQueryHandler CreateHandler(DatabaseContext context)
        {
            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var userContextService = MockingHelper.CreateMock<IUserContextService>();
            uow.Setup(x => x.GetRepository<Event>())
               .Returns(new GenericRepository<Event>(context));

            return new EventGroupInfoQueryHandler(
                Mock.Of<ILogger<EventGroupInfoQueryHandler>>(),
                uow.Object,
                userContextService.Object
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
        public async Task Handle_ShouldReturnEventInfo_WithMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var owner = UserFactory.CreateDefault(ownerId);
            var member1 = UserFactory.CreateDefault(Guid.NewGuid());
            var member2 = UserFactory.CreateDefault(Guid.NewGuid());

            context.Users.AddRange(owner, member1, member2);

            context.Events.Add(new Event
            {
                Id = eventId,
                Name = "Test Event",
                Note = "Test Note",
                Amount = 0,
                UserId = ownerId,
                User = owner,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(1),
                EventMembers =
            {
                new EventMember { UserId = ownerId, EventId = eventId },
                new EventMember { UserId = member1.Id, EventId = eventId },
                new EventMember { UserId = member2.Id, EventId = eventId }
            }
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);

            var result = await handler.Handle(
                new EventGroupInforQuery(eventId),
                CancellationToken.None
            );

            Assert.Equal(eventId, result.Id);
            Assert.Equal("Test Event", result.Name);
            Assert.Equal("Test Note", result.Note);

            Assert.Equal(owner.FullName, result.Owner.FullName);
            Assert.Equal(3, result.TotalMembers);

            Assert.NotNull(result.Members);
            Assert.Equal(2, result.Members.Count);
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyOwner_WhenNoMembers()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var owner = UserFactory.CreateDefault(ownerId);

            context.Users.Add(owner);

            context.Events.Add(new Event
            {
                Id = eventId,
                Name = "Solo Event",
                UserId = ownerId,
                Amount = 0,
                User = owner,
                EventMembers =
            {
                new EventMember { UserId = ownerId }
            }
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);

            var result = await handler.Handle(
                new EventGroupInforQuery(eventId),
                CancellationToken.None
            );

            Assert.Equal("Solo Event", result.Name);
            Assert.Equal(1, result.TotalMembers);
            Assert.Null(result.Members);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenEventNotFound()
        {
            await using var context = CreateDbContext();

            var handler = CreateHandler(context);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new EventGroupInforQuery(Guid.NewGuid()),
                    CancellationToken.None
                )
            );
        }
    }
}
