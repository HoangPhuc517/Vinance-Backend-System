namespace ExpenseAssistant.Tests.Application.Reports
{
    public class ReplyReportCommandHandlerTest : BaseTest
    {
        private readonly ReplyReportCommandHandler _handler;
        private readonly ILogger<ReplyReportCommandHandler> _logger;

        public ReplyReportCommandHandlerTest()
        {
            _logger = LoggerFactory.CreateLogger<ReplyReportCommandHandler>();

            _handler = new ReplyReportCommandHandler(
                UnitOfWork,
                _logger
            );
        }

        // ----------------------------------------------------------
        // CASE 1 — SUCCESS
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReplyReport_WhenValid()
        {
            var report = ReportFactory.CreatePending();
            report.Id = Guid.NewGuid();

            await Context.Reports.AddAsync( report );
            await Context.SaveChangesAsync();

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

            await Context.Reports.AddAsync(report);
            await Context.SaveChangesAsync();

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
        // CASE 6 — Report deleted → treat as Not found
        // ----------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenReportDeleted()
        {
            var report = ReportFactory.CreateDeleted();
            report.Id = Guid.NewGuid();

            await Context.Reports.AddAsync(report);
            await Context.SaveChangesAsync();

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
