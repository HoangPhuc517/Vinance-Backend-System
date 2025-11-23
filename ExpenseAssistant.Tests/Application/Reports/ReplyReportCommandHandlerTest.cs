namespace ExpenseAssistant.Tests.Application.Reports
{
    public class ReplyReportCommandHandlerTest : BaseTest
    {
        private readonly ReplyReportCommandHandler _handler;
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IGenericRepository<Report>> _mockRepo;
        private readonly ILogger<ReplyReportCommandHandler> _logger;

        public ReplyReportCommandHandlerTest()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IGenericRepository<Report>>();
            _logger = LoggerFactory.CreateLogger<ReplyReportCommandHandler>();

            _mockUow.Setup(x => x.GetRepository<Report>())
                    .Returns(_mockRepo.Object);

            _handler = new ReplyReportCommandHandler(
                _mockUow.Object,
                _logger
            );
        }

        private void SetupRepoEntities(IEnumerable<Report> list)
        {
            var queryable = list.AsQueryable();

            _mockRepo.Setup(x => x.Entities).Returns(queryable);
        }

        // ----------------------------------------------------------
        // CASE 1 — SUCCESS
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReplyReport_WhenValid()
        {
            var report = ReportFactory.CreatePending();
            report.Id = Guid.NewGuid();

            SetupRepoEntities(new[] { report });

            _mockRepo.Setup(x => x.UpdateAsync(It.IsAny<Report>()))
                     .Returns(Task.CompletedTask);

            _mockUow.Setup(x => x.SaveAsync())
                    .Returns(Task.CompletedTask);

            var req = new ReplyReportRequest
            {
                ReportId = report.Id,
                Status = ReplyStatus.Approved,
                ReplyContent = "Processed OK"
            };

            var cmd = new ReplyReportCommand(req);

            await _handler.Handle(cmd, default);

            report.Status.Should().Be(ReportStatus.Approved.ToString());
            report.Reply.Should().Be("Processed OK");
            report.ReplyDate.Should().NotBeNull();
        }

        // ----------------------------------------------------------
        // CASE 2 — NOT FOUND
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenNotFound()
        {
            SetupRepoEntities(Array.Empty<Report>());

            var req = new ReplyReportRequest
            {
                ReportId = Guid.NewGuid(),
                Status = ReplyStatus.Approved
            };

            Func<Task> act = () => _handler.Handle(new ReplyReportCommand(req), default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // ----------------------------------------------------------
        // CASE 3 — STATUS != Pending
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenStatusNotPending()
        {
            var report = ReportFactory.CreateApproved();
            report.Id = Guid.NewGuid();

            SetupRepoEntities(new[] { report });

            var req = new ReplyReportRequest
            {
                ReportId = report.Id,
                Status = ReplyStatus.Rejected
            };

            Func<Task> act = () => _handler.Handle(new ReplyReportCommand(req), default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        // ----------------------------------------------------------
        // CASE 4 — SaveAsync FAIL
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDbSaveFails()
        {
            var report = ReportFactory.CreatePending();
            report.Id = Guid.NewGuid();

            SetupRepoEntities(new[] { report });

            _mockRepo.Setup(x => x.UpdateAsync(It.IsAny<Report>()))
                     .Returns(Task.CompletedTask);

            _mockUow.Setup(x => x.SaveAsync())
                    .ThrowsAsync(new Exception("DB save failed"));

            var req = new ReplyReportRequest
            {
                ReportId = report.Id,
                Status = ReplyStatus.Approved
            };

            Func<Task> act = () => _handler.Handle(new ReplyReportCommand(req), default);

            await act.Should().ThrowAsync<Exception>();
        }

        // ----------------------------------------------------------
        // CASE 5 — UpdateAsync FAIL
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUpdateFails()
        {
            var report = ReportFactory.CreatePending();
            report.Id = Guid.NewGuid();

            SetupRepoEntities(new[] { report });

            _mockRepo.Setup(x => x.UpdateAsync(It.IsAny<Report>()))
                     .ThrowsAsync(new Exception("Update failed"));

            var req = new ReplyReportRequest
            {
                ReportId = report.Id,
                Status = ReplyStatus.Approved
            };

            Func<Task> act = () => _handler.Handle(new ReplyReportCommand(req), default);

            await act.Should().ThrowAsync<Exception>();
        }

        // ----------------------------------------------------------
        // CASE 6 — Report deleted → treat as Not found
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenReportDeleted()
        {
            var report = ReportFactory.CreateDeleted();
            report.Id = Guid.NewGuid();

            SetupRepoEntities(new[] { report });

            var req = new ReplyReportRequest
            {
                ReportId = report.Id,
                Status = ReplyStatus.Approved
            };

            Func<Task> act = () => _handler.Handle(new ReplyReportCommand(req), default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }
    }
}
