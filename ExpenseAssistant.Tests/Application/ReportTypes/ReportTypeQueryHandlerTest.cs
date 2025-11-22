namespace ExpenseAssistant.Tests.Application.ReportTypes
{
    public class ReportTypeQueryHandlerTest : BaseTest
    {
        private readonly ReportTypeQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<ReportTypeQueryHandler> _logger;

        public ReportTypeQueryHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();

            _logger = LoggerFactory.CreateLogger<ReportTypeQueryHandler>();

            _handler = new ReportTypeQueryHandler(
                UnitOfWork,
                Mapper,
                _logger
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnPagedList_WhenNoFilter()
        {
            var list = ReportTypeFactory.CreateMany(15);
            await Context.AddRangeAsync(list);
            await SaveAndClearAsync();

            var req = new GetReportTypeRequest { PageIndex = 1, PageSize = 10 };
            var query = new ReportTypeQuery(req);

            var res = await _handler.Handle(query, default);

            res.Should().NotBeNull();
            res.TotalItems.Should().Be(15);
            res.Items.Should().HaveCount(10);
            res.HasNextPage.Should().BeTrue();
        }

        [Fact]
        public async Task Handle_ShouldFilterByKeyword()
        {
            var a = ReportTypeFactory.CreateWithName("Finance");
            var b = ReportTypeFactory.CreateWithName("HR");
            var c = ReportTypeFactory.CreateWithName("Finance-Quarterly");
            await Context.AddRangeAsync(a, b, c);
            await SaveAndClearAsync();

            var req = new GetReportTypeRequest { KeyWord = "finance", PageIndex = 1, PageSize = 10 };
            var query = new ReportTypeQuery(req);

            var res = await _handler.Handle(query, default);

            res.Items.Should().AllSatisfy(item => item.Name.ToLower().Should().Contain("finance"));
            res.TotalItems.Should().Be(2);
        }

        [Fact]
        public async Task Handle_ShouldOrderByName_WhenRequested()
        {
            var a = ReportTypeFactory.CreateWithName("C");
            var b = ReportTypeFactory.CreateWithName("A");
            var c = ReportTypeFactory.CreateWithName("B");
            await Context.AddRangeAsync(a, b, c);
            await SaveAndClearAsync();

            var req = new GetReportTypeRequest { OrderByName = true, PageIndex = 1, PageSize = 10 };
            var query = new ReportTypeQuery(req);

            var res = await _handler.Handle(query, default);

            var names = res.Items.Select(x => x.Name).ToList();
            names.Should().BeInAscendingOrder();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoData()
        {
            var req = new GetReportTypeRequest
            {
                PageIndex = 1,
                PageSize = 10
            };

            var query = new ReportTypeQuery(req);

            var res = await _handler.Handle(query, default);

            res.Should().NotBeNull();
            res.TotalItems.Should().Be(0);
            res.Items.Should().BeEmpty();
        }

    }
}
