using Transaction = ExpenseAssistant.Domain.Entities.Transaction;

namespace ExpenseAssistant.Tests.Application.Events
{
    public class EventListQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdIsNull()
        {
            // Arrange
            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var user = MockingHelper.CreateMock<IUserContextService>();
            user.Setup(s => s.GetUserId()).Returns((Guid?)null);

            var mapper = MockingHelper.CreateMock<IMapper>();

            var handler = new EventListQueryHandler(uow.Object, user.Object, mapper.Object);

            var query = new EventListQuery(new GetEventListRequest());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(query, CancellationToken.None));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoEvents()
        {
            // Arrange
            var userId = Guid.NewGuid();

            var request = new EventListQuery(new GetEventListRequest
            {
                PageIndex = 1,
                PageSize = 10,
                Status = EventStatus.Active
            });

            var user = MockingHelper.CreateMock<IUserContextService>();
            user.Setup(s => s.GetUserId()).Returns(userId);

            var eventRepo = MockingHelper.CreateMock<IGenericRepository<Event>>();
            eventRepo.Setup(s => s.GetPaginationWithIncludesAsync(
                    It.IsAny<string>(),
                    It.IsAny<Expression<Func<Event, bool>>>(),
                    It.IsAny<Func<IQueryable<Event>, IQueryable<Event>>>(),
                    It.IsAny<IEnumerable<Expression<Func<Event, string?>>>>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<Expression<Func<Event, object>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(new BasePaginatedList<Event>(new List<Event>(), 0, 1, 10));

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            uow.Setup(s => s.GetRepository<Event>()).Returns(eventRepo.Object);

            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(m => m.Map<BasePaginatedList<GetEventResponse>>(It.IsAny<BasePaginatedList<Event>>()))
                .Returns(new BasePaginatedList<GetEventResponse>(new List<GetEventResponse>(), 0, 1, 10));

            var handler = new EventListQueryHandler(uow.Object, user.Object, mapper.Object);

            // Act
            var result = await handler.Handle(request, default);

            // Assert
            Assert.Empty(result.Items);
        }

        [Fact]
        public async Task Handle_ShouldMapEvents_AndCalculateAmountUsed_InMemory()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            // Seed dữ liệu
            var event1 = new Event { 
                Id = Guid.NewGuid(), 
                Name = "Event 1", 
                UserId = userId, 
                Amount = 1000, 
                StartDate = DateTimeOffset.UtcNow, 
                EndDate = DateTimeOffset.UtcNow,
                Status = "Active"
            };
            var event2 = new Event { 
                Id = Guid.NewGuid(), 
                Name = "Event 2", 
                UserId = userId, 
                Amount = 2000, 
                StartDate = DateTimeOffset.UtcNow, 
                EndDate = DateTimeOffset.UtcNow,
                Status = "Active"
            };
            await context.Events.AddRangeAsync(event1, event2);

            await context.Transactions.AddRangeAsync(
                new Transaction { EventId = event1.Id, Amount = 100 },
                new Transaction { EventId = event1.Id, Amount = 50 },
                new Transaction { EventId = event2.Id, Amount = 200 }
            );

            await context.SaveChangesAsync();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<BasePaginatedList<GetEventResponse>>(It.IsAny<BasePaginatedList<Event>>()))
                .Returns((BasePaginatedList<Event> src) => new BasePaginatedList<GetEventResponse>(
                    src.Items.Select(e => new GetEventResponse
                    {
                        Id = e.Id,
                        Name = e.Name,
                        AmountUsed = context.Transactions
                            .Where(t => t.EventId == e.Id)
                            .Sum(t => t.Amount)
                    }).ToList(),
                    src.TotalItems,
                    src.CurrentPage,
                    src.PageSize
                ));

            var handler = new EventListQueryHandler(
                new UnitOfWork(context),
                userService.Object,
                mapperMock.Object
            );

            var request = new EventListQuery(new GetEventListRequest
            {
                PageIndex = 1,
                PageSize = 10,
                Status = EventStatus.Active
            });

            // Act
            var result = await handler.Handle(request, default);

            // Assert
            Assert.Equal(200, result.Items[0].AmountUsed);
            Assert.Equal(150, result.Items[^1].AmountUsed);
        }

        [Fact]
        public async Task Handle_ShouldFilterByDateRange_InMemory()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // mỗi test 1 db riêng
                .Options;

            var userId = Guid.NewGuid();

            await using var context = new DatabaseContext(options);

            // Seed dữ liệu
            var endLocal = new DateTimeOffset(2025, 1, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1);
            var event1 = new Event
            {
                UserId = userId,
                Status = "Active",
                StartDate = new DateTimeOffset(2025, 1, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
                Amount = 1000
            };

            var event2 = new Event
            {
                UserId = userId,
                Status = "Active",
                StartDate = new DateTimeOffset(2025, 1, 5, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
                Amount = 2000,
            };

            await context.Events.AddRangeAsync(event1, event2);
            await context.SaveChangesAsync();

            // User context mock
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            // Mapper mock: map Event -> GetEventResponse
            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<BasePaginatedList<GetEventResponse>>(It.IsAny<BasePaginatedList<Event>>()))
                .Returns((BasePaginatedList<Event> src) => new BasePaginatedList<GetEventResponse>(
                    src.Items.Select(e => new GetEventResponse
                    {
                        Id = e.Id,
                        Amount = e.Amount ?? 0,
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        AmountUsed = 0
                    }).ToList(),
                    src.TotalItems,
                    src.CurrentPage,
                    src.PageSize
                ));

            // Tạo handler với UnitOfWork thật
            var handler = new EventListQueryHandler(
                new UnitOfWork(context),
                userService.Object,
                mapperMock.Object
            );

            var filter = new GetEventListRequest
            {
                StartDate = "01/01/2025",
                EndDate = "01/02/2025",
                PageIndex = 1,
                PageSize = 10,
                Status = EventStatus.Active
            };
            var request = new EventListQuery(filter);

            // Act
            var result = await handler.Handle(request, default);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
        }
    }
}
