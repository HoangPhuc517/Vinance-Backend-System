namespace ExpenseAssistant.Tests.Application.Reports
{
    public class DeleteAttachmentReportCommandHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICloudinaryService> _mockCloud;
        private readonly ILogger<DeleteAttachmentReportCommandHandler> _logger;
        private readonly Guid _userId = Guid.NewGuid();

        public DeleteAttachmentReportCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _mockCloud = new Mock<ICloudinaryService>();

            _logger = LoggerFactory.CreateLogger<DeleteAttachmentReportCommandHandler>();
        }

        private async Task<Report> CreateReportAsync(
            Guid typeId,
            string? attachment = "https://file.com/test.pdf",
            string status = "Pending")
        {
            var report = ReportFactory.CreatePending(_userId, typeId);
            report.Attachment = attachment;
            report.Status = status;

            await Context.AddAsync(report);
            await SaveAndClearAsync();

            return report;
        }

        private async Task<ReportType> CreateReportTypeAsync()
        {
            var type = ReportTypeFactory.CreateWithName("A");
            await Context.AddAsync(type);
            await SaveAndClearAsync();
            return type;
        }

        // --------------------------------------------------------------------
        // CASE 1 — SUCCESS
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteAttachment_WhenValid()
        {
            var type = await CreateReportTypeAsync();
            var report = await CreateReportAsync(type.Id);

            _mockCloud
                .Setup(x => x.DeleteFileAsync(report.Attachment!))
                .Returns(Task.CompletedTask);

            var handler = new DeleteAttachmentReportCommandHandler(
                UnitOfWork,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(report.Id);

            await handler.Handle(cmd, default);

            var updated = await Context.Set<Report>().FirstAsync(r => r.Id == report.Id);

            updated.Attachment.Should().BeNull();
            _mockCloud.Verify(x => x.DeleteFileAsync(It.IsAny<string>()), Times.Once);
        }

        // --------------------------------------------------------------------
        // CASE 2 — USER NULL → 401
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var handler = new DeleteAttachmentReportCommandHandler(
                UnitOfWork,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, default));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        // CASE 3 — REPORT NOT FOUND → 404
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow404_WhenReportNotFound()
        {
            var handler = new DeleteAttachmentReportCommandHandler(
                UnitOfWork,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, default));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        // CASE 4 — STATUS != PENDING → 400
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow400_WhenStatusNotPending()
        {
            var type = await CreateReportTypeAsync();

            var report = await CreateReportAsync(
                type.Id,
                status: ReportStatus.Approved.ToString()
            );

            var handler = new DeleteAttachmentReportCommandHandler(
                UnitOfWork,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(report.Id);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, default));

            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        // --------------------------------------------------------------------
        // CASE 5 — NO ATTACHMENT → 400
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow400_WhenNoAttachment()
        {
            var type = await CreateReportTypeAsync();
            var report = await CreateReportAsync(type.Id, attachment: null);

            var handler = new DeleteAttachmentReportCommandHandler(
                UnitOfWork,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(report.Id);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, default));

            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        // --------------------------------------------------------------------
        // CASE 6 — SAVE FAIL → THROW & CLOUD WAS CALLED
        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDbSaveFails_AndStillDeleteAttachment()
        {
            var type = await CreateReportTypeAsync();
            var report = await CreateReportAsync(type.Id);

            _mockCloud
                .Setup(x => x.DeleteFileAsync(report.Attachment!))
                .Returns(Task.CompletedTask);

            // Patch UnitOfWork.SaveAsync để ném lỗi
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.GetRepository<Report>())
                   .Returns(UnitOfWork.GetRepository<Report>());

            uowMock.Setup(x => x.SaveAsync())
                   .ThrowsAsync(new Exception("DB FAIL"));

            var handler = new DeleteAttachmentReportCommandHandler(
                uowMock.Object,
                _mockCloud.Object,
                _mockUser.Object,
                _logger
            );

            var cmd = new DeleteAttachmentReportCommand(report.Id);

            await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, default));

            _mockCloud.Verify(x => x.DeleteFileAsync(report.Attachment!), Times.Once);
        }
    }
}
