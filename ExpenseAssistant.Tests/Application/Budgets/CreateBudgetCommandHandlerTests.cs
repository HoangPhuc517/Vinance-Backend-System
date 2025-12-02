
namespace ExpenseAssistant.Tests.Application.Budgets
{
	public class CreateBudgetCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task CreateBudget_ShouldCreateBudget_WithCorrectUtcDates()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                 .Options;
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                await context.SaveChangesAsync();
            }
            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = category.Id,
                    Amount = 500,
                    StartDate = new DateTimeOffset(2025, 10, 10, 0, 0, 0, TimeSpan.FromHours(7)),
                    EndDate = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.FromHours(7)),
                    Note = "Created Budget"
                };
                var command = new CreateBudgetCommand(request, false);

                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
                var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
                featurePermissionUtilMock
                    .Setup(x => x.CanUseFeatureAsync(user.Id, It.IsAny<FeatureType>()))
                    .ReturnsAsync((true, (string?)null));
                featurePermissionUtilMock
                    .Setup(x => x.IncrementFeatureUsageAsync(user.Id, It.IsAny<FeatureType>()))
                    .Returns(Task.CompletedTask);

                var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow, mapper, featurePermissionUtilMock.Object);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);
                var budget = await context.Budgets.FirstAsync();
                // Assert
                Assert.Equal(result, budget.Id);
                Assert.Equal(new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero), budget.StartDate);
                Assert.Equal(new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1), budget.EndDate);
                Assert.Equal(user.Id, budget.UserId);
                Assert.Equal(500, budget.Amount);
            }
        }

        [Fact]
        public async Task CreateBudget_ShouldThrowConflict_WhenBudgetExists()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                 .Options;
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            // Existing budget to replace
            var endLocal = new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero)
                   .AddTicks(-1);
            var existing = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = category.Id,
                StartDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
                Amount = 200
            };

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.Budgets.Add(existing);
                await context.SaveChangesAsync();
            }
            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = category.Id,
                    Amount = 500,
                    StartDate = new DateTimeOffset(2025, 10, 10, 0, 0, 0, TimeSpan.FromHours(7)),
                    EndDate = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.FromHours(7)),
                    Note = "Created Budget"
                };
                var command = new CreateBudgetCommand(request, false);

                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
                var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
                featurePermissionUtilMock
                    .Setup(x => x.CanUseFeatureAsync(user.Id, It.IsAny<FeatureType>()))
                    .ReturnsAsync((true, (string?)null));

                var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow, mapper, featurePermissionUtilMock.Object);

                // Act
                var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));

                // Assert
                Assert.Equal(StatusCodes.Status409Conflict, ex.ErrorCode);
                Assert.Equal(ErrorMessages.ErrorMessageConflictBudgetInfor, ex.ErrorMessage);
            }
        }

        [Fact]
        public async Task CreateBudget_ShouldThrowUnauthorized_WhenUserIdIsNull()
        {
            // Arrange
            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var mapper = MockingHelper.CreateMock<IMapper>();

            var request = new BudgetRequest
            {
                CategoryId = Guid.NewGuid(),
                Amount = 500,
                StartDate = new DateTimeOffset(2025, 10, 10, 17, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 10, 19, 16, 59, 59, TimeSpan.Zero),
                Note = "Created Budget"
            };
            var command = new CreateBudgetCommand(request, false);
            var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
            var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
            var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow.Object, mapper.Object, featurePermissionUtilMock.Object);

            // Act + Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, default)
            );

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task CreateBudget_ShouldSetStatusNotStarted_WhenStartDateIsInFuture()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                 .Options;
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                await context.SaveChangesAsync();
            }
            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = category.Id,
                    Amount = 500,
                    StartDate = DateTimeOffset.UtcNow.AddDays(5).Date,
                    EndDate = DateTimeOffset.UtcNow.AddDays(10).Date,
                    Note = "Created Budget"
                };
                var command = new CreateBudgetCommand(request, false);

                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
                var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
                featurePermissionUtilMock
                    .Setup(x => x.CanUseFeatureAsync(user.Id, It.IsAny<FeatureType>()))
                    .ReturnsAsync((true, (string?)null));
                featurePermissionUtilMock
                    .Setup(x => x.IncrementFeatureUsageAsync(user.Id, It.IsAny<FeatureType>()))
                    .Returns(Task.CompletedTask);

                var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow, mapper, featurePermissionUtilMock.Object);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);
                var budget = await context.Budgets.FirstAsync();
                // Assert
                Assert.Equal(result, budget.Id);
                Assert.Equal(request.StartDate.Date, budget.StartDate.AddHours(7).Date);
                Assert.Equal(request.EndDate.AddDays(1).AddTicks(-1).Date, budget.EndDate.AddHours(7).Date);
                Assert.Equal(user.Id, budget.UserId);
                Assert.Equal(BudgetStatus.NotStarted.ToString(), budget.Status);
                Assert.Equal(500, budget.Amount);
            }
        }

        [Fact]
        public async Task CreateBudget_ShouldRecalculateAmountUsed_WhenTransactionsExist()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                 .Options;
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            var transactions = new List<Transaction>
                {
                new Transaction
                {
                    User = user,
                    CategoryId = category.Id,
                    Amount = 100,
                    TransactionDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero).AddDays(4)
                },
                new Transaction
                {
                    User = user,
                    CategoryId = category.Id,
                    Amount = 50,
                    TransactionDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero).AddDays(5)
                }
            };

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.Transactions.AddRange(transactions);
                await context.SaveChangesAsync();
            }
            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = category.Id,
                    Amount = 500,
                    StartDate = new DateTimeOffset(2025, 10, 10, 0, 0, 0, TimeSpan.FromHours(7)),
                    EndDate = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.FromHours(7)),
                    Note = "Updated Budget"
                };
                var command = new CreateBudgetCommand(request, false);

                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
                var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
                featurePermissionUtilMock
                    .Setup(x => x.CanUseFeatureAsync(user.Id, It.IsAny<FeatureType>()))
                    .ReturnsAsync((true, (string?)null));
                featurePermissionUtilMock
                    .Setup(x => x.IncrementFeatureUsageAsync(user.Id, It.IsAny<FeatureType>()))
                    .Returns(Task.CompletedTask);

                var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow, mapper, featurePermissionUtilMock.Object);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);

                await context.SaveChangesAsync();

                var budget = await context.Budgets.FirstAsync();

                // Assert
                Assert.Equal(150, budget.AmountUsed);
                Assert.Equal(request.Note, budget.Note);
                Assert.Equal(500, budget.Amount);
                Assert.Equal(result, budget.Id);
            }
        }

        [Fact]
        public async Task CreateBudget_ShouldReplaceSuccessfull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                 .Options;
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            // Existing budget to replace
            var endLocal = new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1);
            var existing = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = category.Id,
                StartDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
                Amount = 200
            };

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.Budgets.Add(existing);
                await context.SaveChangesAsync();
            }
            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = category.Id,
                    Amount = 500,
                    StartDate = new DateTimeOffset(2025, 10, 10, 0, 0, 0, TimeSpan.FromHours(7)),
                    EndDate = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.FromHours(7)),
                    Note = "Updated Budget"
                };
                var command = new CreateBudgetCommand(request, true);

                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var logger = MockingHelper.CreateMock<ILogger<CreateBudgetCommandHandler>>();
                var featurePermissionUtilMock = MockingHelper.CreateMock<IFeaturePermissionUtil>();
                featurePermissionUtilMock
                    .Setup(x => x.CanUseFeatureAsync(user.Id, It.IsAny<FeatureType>()))
                    .ReturnsAsync((true, (string?)null));

                var handler = new CreateBudgetCommandHandler(logger.Object, userMock.Object, uow, mapper, featurePermissionUtilMock.Object);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);

                await context.SaveChangesAsync();

                var budget = await context.Budgets.FirstAsync();

                // Assert
                Assert.Equal(request.Note, budget.Note);
                Assert.Equal(500, budget.Amount);
                Assert.Equal(result, budget.Id);
            }
        }
    }
}
