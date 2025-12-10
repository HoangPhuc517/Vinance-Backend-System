namespace ExpenseAssistant.Tests.Application.Events
{
    public class EventDetailQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnEventDetailSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            var categories = new List<DefaultCategory>()
            {
                DefaultCategoryFactory.CreateDefault("Eat", "Expanse"),
                DefaultCategoryFactory.CreateDefault("Drink", "Expense")
            };

            await context.DefaultCategories.AddRangeAsync(categories);

            var evt = new Event
            {
                Id = eventId,
                Name = "Test Event",
                UserId = userId,
                Amount = 1000,
                StartDate = DateTimeOffset.UtcNow.AddDays(-5),
                EndDate = DateTimeOffset.UtcNow.AddDays(5),
            };
            await context.Events.AddAsync(evt);

            var transactions = new List<Transaction>
            {
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    EventId = eventId, 
                    UserId = userId, 
                    Amount = 100, 
                    TransactionDate = DateTimeOffset.UtcNow, 
                    CategoryId = categories[0].Id 
                },
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    EventId = eventId, 
                    UserId = userId, 
                    Amount = 50, 
                    TransactionDate = DateTimeOffset.UtcNow.AddDays(2), 
                    CategoryId = categories[1].Id 
                },
            };
            await context.Transactions.AddRangeAsync(transactions);

            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(m => m.Map<GetEventDetailResponse>(It.IsAny<Event>()))
                  .Returns((Event e) => new GetEventDetailResponse
                  {
                      Id = e.Id,
                      Name = e.Name,
                      AmountUsed = 0,
                      TransactionGroups = new List<TransactionDateGroup>()
                      {
                          new TransactionDateGroup
                          {
                              TransactionDate = DateTimeOffset.UtcNow.Date,
                              Transactions = new List<EventTransaction>()
                          }
                      }
                  });

            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            categoryUtil.Setup(c => c.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<Guid?>()))
            .ReturnsAsync((IEnumerable<Guid> ids, Guid? userId) =>
                categories
                    .Where(d => ids.Contains(d.Id))
                    .ToDictionary(d => d.Id, d => new CategoryLookupResponse
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Icon = null,
                    })
            );

            var handler = new EventDetailQueryHandler(new UnitOfWork(context), userService.Object, mapper.Object, categoryUtil.Object);

            var query = new EventDetailQuery(eventId, 1, 10);

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(eventId, result.Id);
            Assert.Equal(150, result.AmountUsed);
            Assert.Equal(2, result.TransactionGroups.Count);
            Assert.Equal("Eat", result.TransactionGroups[0].Transactions[0].Category.Name);
            Assert.Equal("Drink", result.TransactionGroups[1].Transactions[0].Category.Name);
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

            var mapper = MockingHelper.CreateMock<IMapper>();
            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();

            var handler = new EventDetailQueryHandler(new UnitOfWork(context), userService.Object, mapper.Object, categoryUtil.Object);
            var query = new EventDetailQuery(Guid.NewGuid(), 1, 10);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow404_WhenEventNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var mapper = MockingHelper.CreateMock<IMapper>();
            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();

            var handler = new EventDetailQueryHandler(new UnitOfWork(context), userService.Object, mapper.Object, categoryUtil.Object);
            var query = new EventDetailQuery(Guid.NewGuid(), 1, 10); // Event không tồn tại

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, default));
            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
        }
    }
}
