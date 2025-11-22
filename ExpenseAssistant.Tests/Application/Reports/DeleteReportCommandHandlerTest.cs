namespace ExpenseAssistant.Tests.Application.Reports
{
    public class DeleteReportCommandHandlerTest : BaseTest
    {
        private readonly DeleteReportCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICloudinaryService> _mockCloud;
        private readonly ILogger<DeleteReportCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public DeleteReportCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _mockCloud = new Mock<ICloudinaryService>();

            _logger = LoggerFactory.CreateLogger<DeleteReportCommandHandler>();

            _handler = new DeleteReportCommandHandler(
                UnitOfWork,
                _mockUser.Object,
                _logger,
                _mockCloud.Object
            );
        }

        private async Task<Report> AddToDbAsync(Report report)
        {
            await Context.Set<Report>().AddAsync(report);
            await SaveAndClearAsync();
            return report;
        }

        // ------------------------------------------------------------
        // CASE 1 — SUCCESS (NO ATTACHMENT)
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteReport_WhenValid_NoAttachment()
        {
            var report = await AddToDbAsync(
                ReportFactory.CreatePending(userId: _userId)
            );

            var cmd = new DeleteReportCommand(report.Id);

            await _handler.Handle(cmd, default);

            var lookup = await Context.Set<Report>().FirstOrDefaultAsync(x => x.Id == report.Id);
            lookup.Should().BeNull();
        }

        // ------------------------------------------------------------
        // SUCCESS WHEN HAS ATTACHMENT
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteReport_AndDeleteFile_WhenHasAttachment()
        {
            var report = await AddToDbAsync(
                ReportFactory.CreateWithOldAttachment("https://cloudinary.com/a.pdf", userId: _userId)
            );

            _mockCloud.Setup(x => x.DeleteFileAsync(It.IsAny<string>()))
                      .Returns(Task.CompletedTask);

            var cmd = new DeleteReportCommand(report.Id);

            await _handler.Handle(cmd, default);

            _mockCloud.Verify(x => x.DeleteFileAsync("https://cloudinary.com/a.pdf"), Times.Once);

            var lookup = await Context.Set<Report>().FirstOrDefaultAsync(x => x.Id == report.Id);
            lookup.Should().BeNull();
        }

        // ------------------------------------------------------------
        // USER NULL → 401
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var report = await AddToDbAsync(
                ReportFactory.CreatePending(userId: _userId)
            );

            var cmd = new DeleteReportCommand(report.Id);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // ------------------------------------------------------------
        // NOT FOUND → 404
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenReportNotFound()
        {
            var cmd = new DeleteReportCommand(Guid.NewGuid());

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // ------------------------------------------------------------
        // STATUS != Pending → 400
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenStatusNotPending()
        {
            var report = await AddToDbAsync(
                ReportFactory.CreateApproved(userId: _userId)
            );

            var cmd = new DeleteReportCommand(report.Id);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        // ------------------------------------------------------------
        // CLOUDINARY FAIL → THROW
        // ------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCloudinaryDeleteFails()
        {
            var report = await AddToDbAsync(
                ReportFactory.CreateWithOldAttachment("https://cloudinary.com/a.pdf", userId: _userId)
            );

            _mockCloud
                .Setup(x => x.DeleteFileAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Cloud error"));

            var cmd = new DeleteReportCommand(report.Id);

            Func<Task> act = () => _handler.Handle(cmd, default);

            await act.Should().ThrowAsync<Exception>();

            // Report không bị xóa
            var exists = await Context.Set<Report>().AnyAsync(x => x.Id == report.Id);
            exists.Should().BeTrue();
        }
    }
}
