namespace ExpenseAssistant.Tests.Application.EventMembers
{
    public class RemoveEventMemberCommandHandlerTests
    {
        private static DatabaseContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DatabaseContext(options);
        }

        private static RemoveEventMemberCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId
        )
        {
            var uow = MockingHelper.CreateMock<IUnitOfWork>();

            uow.Setup(x => x.GetRepository<Event>())
                .Returns(new GenericRepository<Event>(context));

            uow.Setup(x => x.GetRepository<EventMember>())
                .Returns(new GenericRepository<EventMember>(context));

            uow.Setup(x => x.GetRepository<Transaction>())
                .Returns(new GenericRepository<Transaction>(context));

            uow.Setup(x => x.SaveAsync())
                .Returns(Task.CompletedTask);

            var userContext = Mock.Of<IUserContextService>(
                u => u.GetUserId() == userId
            );

            return new RemoveEventMemberCommandHandler(
                Mock.Of<ILogger<RemoveEventMemberCommandHandler>>(),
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
                    new RemoveEventMemberCommand(Guid.NewGuid(), Guid.NewGuid()),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenEventNotFoundOrNotOwner()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var handler = CreateHandler(context, ownerId);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new RemoveEventMemberCommand(Guid.NewGuid(), Guid.NewGuid()),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenMemberNotFound()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.Add(UserFactory.CreateDefault(ownerId));

            context.Events.Add(new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = ownerId
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, ownerId);

            await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new RemoveEventMemberCommand(eventId, memberId),
                    CancellationToken.None
                )
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenMemberHasTransaction()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(ownerId),
                UserFactory.CreateDefault(memberId)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = ownerId
            });

            context.EventMembers.Add(new EventMember
            {
                EventId = eventId,
                UserId = memberId
            });

            var tran = TransactionFactory.CreateDefault(
                memberId,
                Guid.NewGuid(),
                50000
            );
            tran.EventId = eventId;

            context.Transactions.Add(tran);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, ownerId);

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(
                    new RemoveEventMemberCommand(eventId, memberId),
                    CancellationToken.None
                )
            );

            Assert.Equal(
                ErrorMessages.ErrorMessageDeleteEventMember,
                ex.ErrorMessage
            );
        }

        [Fact]
        public async Task Handle_ShouldSoftDeleteMember_WhenValid()
        {
            await using var context = CreateDbContext();

            var ownerId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(ownerId),
                UserFactory.CreateDefault(memberId)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                Amount = 0,
                UserId = ownerId
            });

            var eventMember = new EventMember
            {
                EventId = eventId,
                UserId = memberId
            };

            context.EventMembers.Add(eventMember);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, ownerId);

            var result = await handler.Handle(
                new RemoveEventMemberCommand(eventId, memberId),
                CancellationToken.None
            );

            Assert.True(result);

            var updatedMember = await context.EventMembers.FirstAsync();
            Assert.True(updatedMember.IsDeleted);
            Assert.NotNull(updatedMember.DeletedTime);
        }
    }
}
