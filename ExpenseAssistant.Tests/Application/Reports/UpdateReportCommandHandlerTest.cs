namespace ExpenseAssistant.Tests.Application.Reports
{
    public class UpdateReportCommandHandlerTest : BaseTest
    {
        private readonly UpdateReportCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser = new();
        private readonly Mock<ICloudinaryService> _mockCloud = new();
        private readonly ILogger<UpdateReportCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public UpdateReportCommandHandlerTest()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _logger = LoggerFactory.CreateLogger<UpdateReportCommandHandler>();

            _handler = new UpdateReportCommandHandler(
                UnitOfWork,
                _mockUser.Object,
                Mapper,
                _logger,
                _mockCloud.Object
            );
        }

        private static IFormFile CreateFakeFile(string name = "file.pdf")
        {
            var bytes = new byte[] { 1, 2, 3, 4 };
            return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", name)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };
        }

        private async Task<ReportType> CreateRealTypeAsync()
        {
            var type = ReportTypeFactory.CreateDefault();
            await Context.AddAsync(type);
            await SaveAndClearAsync();
            return type;
        }

        // ------------------------------------------------------
        // 1. UPDATE THÀNH CÔNG
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateSuccessfully_WhenValid()
        {
            var type = await CreateRealTypeAsync();

            var report = ReportFactory.CreatePending(_userId, type.Id);
            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var req = new ReportRequest
            {
                Title = "Updated",
                Content = "Updated content",
                ReportTypeId = type.Id
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            await _handler.Handle(cmd, default);

            var updated = await Context.Set<Report>().FindAsync(report.Id);

            updated.Should().NotBeNull();
            updated!.Title.Should().Be("Updated");
            updated.Content.Should().Be("Updated content");
        }

        // ------------------------------------------------------
        // 2. UPDATE VỚI FILE MỚI → UPLOAD + DELETE FILE CŨ
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUploadAndReplaceOldFile_WhenNewFileProvided()
        {
            var type = await CreateRealTypeAsync();

            var oldUrl = "https://old.com/old.pdf";
            var report = ReportFactory.CreateWithOldAttachment(oldUrl, _userId, type.Id);

            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var newFile = CreateFakeFile();

            _mockCloud.Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                      .ReturnsAsync("https://new.com/new.pdf");

            _mockCloud.Setup(x => x.DeleteFileAsync(oldUrl))
                      .Returns(Task.CompletedTask);

            var req = new ReportRequest
            {
                Title = "New Title",
                Content = "New Content",
                ReportTypeId = type.Id,
                AttachmentFile = newFile
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            await _handler.Handle(cmd, default);

            var updated = await Context.Set<Report>().FindAsync(report.Id);

            updated!.Attachment.Should().Be("https://new.com/new.pdf");

            _mockCloud.Verify(x => x.DeleteFileAsync(oldUrl), Times.Once);
        }

        // ------------------------------------------------------
        // 3. REPORT KHÔNG TỒN TẠI → 404
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow404_WhenReportNotFound()
        {
            var req = new ReportRequest
            {
                Title = "x",
                Content = "y",
                ReportTypeId = Guid.NewGuid()
            };

            var cmd = new UpdateReportCommand(Guid.NewGuid(), req);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // ------------------------------------------------------
        // 4. USER KHÔNG PHẢI OWNER → 404
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow404_WhenNotOwner()
        {
            var type = await CreateRealTypeAsync();

            var report = ReportFactory.CreatePending(Guid.NewGuid(), type.Id); // khác user

            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var req = new ReportRequest
            {
                Title = "x",
                Content = "y",
                ReportTypeId = type.Id
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // ------------------------------------------------------
        // 5. STATUS != PENDING → 400
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow400_WhenStatusNotPending()
        {
            var type = await CreateRealTypeAsync();

            var report = ReportFactory.CreateApproved(_userId, type.Id);

            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var req = new ReportRequest
            {
                Title = "x",
                Content = "y",
                ReportTypeId = type.Id
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            var ex = await Assert.ThrowsAsync<BaseException>(() => _handler.Handle(cmd, default));
            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        // ------------------------------------------------------
        // 6. UPLOAD FILE FAIL → DELETE FILE MỚI (rollback)
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldRollback_WhenUploadFails()
        {
            var type = await CreateRealTypeAsync();

            var report = ReportFactory.CreatePending(_userId, type.Id);

            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var file = CreateFakeFile();

            _mockCloud.Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                      .ThrowsAsync(new BaseException(400, "Upload failed"));

            var req = new ReportRequest
            {
                Title = "x",
                Content = "y",
                ReportTypeId = type.Id,
                AttachmentFile = file
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            await Assert.ThrowsAsync<BaseException>(() => _handler.Handle(cmd, default));

            // Không delete file vì upload chưa return link
            _mockCloud.Verify(x => x.DeleteFileAsync(It.IsAny<string>()), Times.Never);
        }

        // ------------------------------------------------------
        // 7. SAVE DB FAIL → DELETE FILE MỚI
        // ------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteNewFile_WhenDbSaveFails()
        {
            var type = await CreateRealTypeAsync();

            var report = ReportFactory.CreatePending(_userId, type.Id);
            await Context.AddAsync(report);
            await SaveAndClearAsync();

            var file = CreateFakeFile();

            _mockCloud.Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                      .ReturnsAsync("https://new.com/file.pdf");

            var realUow = new UnitOfWork(Context);

            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.GetRepository<Report>())
                   .Returns(realUow.GetRepository<Report>());
            uowMock.Setup(x => x.GetRepository<ReportType>())
                   .Returns(realUow.GetRepository<ReportType>());
            uowMock.Setup(x => x.GetRepository<User>())
                   .Returns(realUow.GetRepository<User>());
            uowMock.Setup(x => x.SaveAsync())
                   .ThrowsAsync(new Exception("DB Save Failed"));

            var handler = new UpdateReportCommandHandler(
                uowMock.Object,
                _mockUser.Object,
                Mapper,
                _logger,
                _mockCloud.Object
            );

            var req = new ReportRequest
            {
                Title = "x",
                Content = "y",
                ReportTypeId = type.Id,
                AttachmentFile = file
            };

            var cmd = new UpdateReportCommand(report.Id, req);

            await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, default));

            _mockCloud.Verify(
                x => x.DeleteFileAsync("https://new.com/file.pdf"),
                Times.Once
            );
        }
    }
}
