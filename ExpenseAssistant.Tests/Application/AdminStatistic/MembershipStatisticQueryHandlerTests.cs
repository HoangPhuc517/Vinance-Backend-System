using ExpenseAssistant.Application.Handlers.AdminStatistic.MembershipStatistic;

namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class MembershipStatisticQueryHandlerTests : BaseTest
    {
        private static MembershipStatisticQueryHandler CreateHandler(
            DatabaseContext context,
            Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Membership>())
                .Returns(new GenericRepository<Membership>(context));

            uowMock.Setup(u => u.SaveAsync())
                .Returns(async () =>
                {
                    await context.SaveChangesAsync();
                });

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m =>
                    m.Map<BasePaginatedList<MembershipStatisticResponse>>(
                        It.IsAny<BasePaginatedList<Membership>>()))
                .Returns((BasePaginatedList<Membership> src) =>
                    new BasePaginatedList<MembershipStatisticResponse>(
                        src.Items.Select(m => new MembershipStatisticResponse
                        {
                            Id = m.Id,
                            StartDate = m.StartDate ?? DateTimeOffset.UtcNow,
                            EndDate = m.EndDate ?? DateTimeOffset.UtcNow,
                            IsAutoRenew = m.IsAutoRenew,
                            Source = m.Source,
                            CreatedTime = m.CreatedTime.ToString(),
                            buyer = new Buyer
                            {
                                FullName = m.User.FullName,
                                AvatarUrl = m.User.AvatarUrl
                            },
                            plan = new Plan
                            {
                                Name = m.Subscription.Name,
                                Price = m.Subscription.Price
                            }
                        }).ToList(),
                        src.TotalItems,
                        src.CurrentPage,
                        src.PageSize
                    ));

            var loggerMock = MockingHelper.CreateMock<ILogger<MembershipStatisticQueryHandler>>();

            return new MembershipStatisticQueryHandler(
                uowMock.Object,
                userService.Object,
                mapperMock.Object,
                loggerMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnMembershipStatisticList_WhenValid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var sub = SubscriptionFactory.CreatePremium();

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(sub);

            await context.Memberships.AddRangeAsync(
                MembershipFactory.Create(user, sub, null, true),
                MembershipFactory.Create(user, sub, null, false)
            );

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var query = new MembershipStatisticQuery(new GetMembershipStatisticRequest
            {
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task Handle_ShouldReturnMemberships_BySubscription()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var basic = SubscriptionFactory.CreateBasic();
            var premium = SubscriptionFactory.CreatePremium();

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddRangeAsync(basic, premium);

            await context.Memberships.AddRangeAsync(
                MembershipFactory.Create(user, basic, null, true),
                MembershipFactory.Create(user, premium, null, true)
            );

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var query = new MembershipStatisticQuery(new GetMembershipStatisticRequest
            {
                SubscriptionId = premium.Id,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
            Assert.Equal("Premium", result.Items[0].plan.Name);
        }

        [Fact]
        public async Task Handle_ShouldSearchByUserOrPlanName()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            user.FullName = "Alice Wonderland";
            var sub = SubscriptionFactory.CreatePremium();

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(sub);

            await context.Memberships.AddAsync(
                MembershipFactory.Create(user, sub, null, true)
            );

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var query = new MembershipStatisticQuery(new GetMembershipStatisticRequest
            {
                Keyword = "Alice",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
            Assert.Equal("Alice Wonderland", result.Items[0].buyer.FullName);
        }
    }
}