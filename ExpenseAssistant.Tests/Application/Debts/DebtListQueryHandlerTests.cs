namespace ExpenseAssistant.Tests.Application.Debts
{
    public class DebtListQueryHandlerTests : BaseTest
    {
        private static DebtListQueryHandler CreateHandler(
        DatabaseContext context,
        Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.GetRepository<DefaultCategory>()).Returns(new GenericRepository<DefaultCategory>(context));
            uowMock.Setup(u => u.GetRepository<Debt>()).Returns(new GenericRepository<Debt>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<BasePaginatedList<DebtItem>>(It.IsAny<BasePaginatedList<Debt>>()))
                .Returns((BasePaginatedList<Debt> src) => new BasePaginatedList<DebtItem>(
                    src.Items.Select(e => new DebtItem
                    {
                        Id = e.Id,
                        Owner = e.Owner,
                        Amount = e.Amount,
                        Remain = e.Remain,
                        IsPaid = e.IsPaid,
                        Type = e.Type,
                        CreatedTime = e.CreatedTime
                    }).ToList(),
                    src.TotalItems,
                    src.CurrentPage,
                    src.PageSize
                ));

            return new DebtListQueryHandler(
                uowMock.Object,
                userService.Object,
                mapperMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var query = new DebtListQuery(new GetListDebtRequest { PageIndex = 1, PageSize = 10 });
            var handler = CreateHandler(context, null);

            // Act
            var act = () => handler.Handle(query, CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<BaseException>(act);
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnDebtList_IsPaidEqualTrue_AllType_WhenValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debts = new List<Debt>() 
            { 
                DebtFactory.CreateDefault(user, amount: 100000), 
                DebtFactory.CreateDefault(user, amount: 200000),
                DebtFactory.CreateDefault(user, "Lend", 300000)
            };
            debts[0].Owner = "Alice";
            debts[0].Remain = 50000;
            debts[0].IsPaid = false;

            debts[1].Owner = "Bob";
            debts[1].Remain = 0;
            debts[1].IsPaid = true;

            debts[2].Owner = "Charlie";
            debts[2].Remain = 150000;
            debts[2].IsPaid = false;

            await context.Debts.AddRangeAsync(debts);
            await context.SaveChangesAsync();                

            var handler = CreateHandler(context, user.Id);

            var request = new GetListDebtRequest
            {
                PageIndex = 1,
                PageSize = 10,
                IsPaid = true,
                Search = null,
                Type = null
            };

            var query = new DebtListQuery(request);

            // Act
            var response = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(response);
            Assert.Single(response.Debts.Items);
            Assert.Equal("Bob", response.Debts.Items[0].Owner);
        }

        [Fact]
        public async Task Handle_ShouldReturnDebtList_IsPaidEqualFalse_Borrow_WhenValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debts = new List<Debt>()
            {
                DebtFactory.CreateDefault(user, amount: 100000),
                DebtFactory.CreateDefault(user, amount: 200000),
                DebtFactory.CreateDefault(user, "Lend", 300000)
            };
            debts[0].Owner = "Alice";
            debts[0].Remain = 50000;
            debts[0].IsPaid = false;

            debts[1].Owner = "Bob";
            debts[1].Remain = 0;
            debts[1].IsPaid = true;

            debts[2].Owner = "Charlie";
            debts[2].Remain = 150000;
            debts[2].IsPaid = false;

            await context.Debts.AddRangeAsync(debts);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var request = new GetListDebtRequest
            {
                PageIndex = 1,
                PageSize = 10,
                IsPaid = false,
                Search = null,
                Type = DebtType.Borrow
            };

            var query = new DebtListQuery(request);

            // Act
            var response = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(response);
            Assert.Single(response.Debts.Items);
            Assert.Equal("Alice", response.Debts.Items[0].Owner);
            Assert.Equal(50000, response.TotalAmount);
        }

        [Fact]
        public async Task Handle_ShouldReturnDebtList_IsPaidEqualFalse_Lend_WhenValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debts = new List<Debt>()
            {
                DebtFactory.CreateDefault(user, amount: 100000),
                DebtFactory.CreateDefault(user, amount: 200000),
                DebtFactory.CreateDefault(user, "Lend", 300000)
            };
            debts[0].Owner = "Alice";
            debts[0].Remain = 50000;
            debts[0].IsPaid = false;

            debts[1].Owner = "Bob";
            debts[1].Remain = 0;
            debts[1].IsPaid = true;

            debts[2].Owner = "Charlie";
            debts[2].Remain = 150000;
            debts[2].IsPaid = false;

            await context.Debts.AddRangeAsync(debts);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var request = new GetListDebtRequest
            {
                PageIndex = 1,
                PageSize = 10,
                IsPaid = false,
                Search = null,
                Type = DebtType.Lend
            };

            var query = new DebtListQuery(request);

            // Act
            var response = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(response);
            Assert.Single(response.Debts.Items);
            Assert.Equal("Charlie", response.Debts.Items[0].Owner);
            Assert.Equal(150000, response.TotalAmount);
        }
    }
}
