using ExpenseAssistant.Application.Queries.Reports;

namespace ExpenseAssistant.Tests.Application.Reports
{
    public class ReportQueryHandlerTest : BaseTest
    {
        private readonly ReportQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<ReportQueryHandler> _logger;

        private readonly Guid _userA = Guid.NewGuid();
        private readonly Guid _userB = Guid.NewGuid();
        private readonly Guid _typeId1 = Guid.NewGuid();

        public ReportQueryHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();

            _logger = CreateLogger<ReportQueryHandler>();

            _handler = new ReportQueryHandler(
                UnitOfWork,
                Mapper,
                _mockUser.Object,
                _logger
            );
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow401_WhenNoRole()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new List<string>());

            var req = new GetReportRequest { PageIndex = 1, PageSize = 10 };
            var query = new ReportQuery(req);

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow403_WhenUserIsNotAdmin_ButFilterByUserId()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new[] { RoleEnum.Member.ToString() });
            _mockUser.Setup(x => x.GetUserId()).Returns(_userA);

            var req = new GetReportRequest
            {
                UserId = _userB,  // forbidden
                PageIndex = 1,
                PageSize = 10
            };

            var query = new ReportQuery(req);

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnPagedList_ForUserRole()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new[] { RoleEnum.Member.ToString() });
            _mockUser.Setup(x => x.GetUserId()).Returns(_userA);

            var list = new List<Report>
            {
                ReportFactory.CreateFromUser(_userA),
                ReportFactory.CreateFromUser(_userA),
                ReportFactory.CreateFromUser(_userB)
            };

            await Context.Reports.AddRangeAsync(list);
            await SaveAndClearAsync();

            var req = new GetReportRequest { PageIndex = 1, PageSize = 10 };
            var query = new ReportQuery(req);

            var res = await _handler.Handle(query, default);

            res.Should().NotBeNull();
            res.TotalItems.Should().Be(2);
        }

        [Fact]
        public async Task Handle_ShouldAllowFilteringByUserId_WhenAdmin()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new[] { RoleEnum.Admin.ToString() });
            _mockUser.Setup(x => x.GetUserId()).Returns(Guid.NewGuid());

            var reportTypeId = Guid.NewGuid();

            await Context.ReportTypes.AddAsync(new ReportType
            {
                Id = reportTypeId,
                Name = "Type A"
            });

            await Context.Users.AddRangeAsync(
                new User { Id = _userA, Email = "a@test.com", PasswordHash = "x", FullName = "A" },
                new User { Id = _userB, Email = "b@test.com", PasswordHash = "x", FullName = "B" }
            );

            await SaveAndClearAsync();

            var list = new List<Report>
            {
                ReportFactory.CreateFromUser(_userA),
                ReportFactory.CreateFromUser(_userB),
                ReportFactory.CreateFromUser(_userB)
            };

            // Fix reportTypeId assigned inside ReportFactory
            foreach (var r in list)
                r.ReportTypeId = reportTypeId;

            await Context.Reports.AddRangeAsync(list);
            await SaveAndClearAsync();

            var req = new GetReportRequest
            {
                UserId = _userB,
                PageIndex = 1,
                PageSize = 10
            };

            var query = new ReportQuery(req);

            // Act
            var res = await _handler.Handle(query, default);

            // Assert
            res.Items.Should().HaveCount(2);
            res.Items.Should().AllSatisfy(r => r.User.Id.Should().Be(_userB));
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByReportType()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new[] { RoleEnum.Admin.ToString() });

            var r1 = ReportFactory.CreateDefault(reportTypeId: _typeId1);
            var r2 = ReportFactory.CreateDefault(reportTypeId: _typeId1);
            var r3 = ReportFactory.CreateDefault(reportTypeId: Guid.NewGuid());

            await Context.Reports.AddRangeAsync(r1, r2, r3);
            await SaveAndClearAsync();

            var req = new GetReportRequest { ReportTypeId = _typeId1, PageIndex = 1, PageSize = 10 };

            var query = new ReportQuery(req);
            var res = await _handler.Handle(query, default);

            res.TotalItems.Should().Be(2);
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoData()
        {
            _mockUser.Setup(x => x.GetRoles()).Returns(new[] { RoleEnum.Admin.ToString() });

            var req = new GetReportRequest { PageIndex = 1, PageSize = 10 };
            var query = new ReportQuery(req);

            var res = await _handler.Handle(query, default);

            res.TotalItems.Should().Be(0);
            res.Items.Should().BeEmpty();
        }
    }
}
