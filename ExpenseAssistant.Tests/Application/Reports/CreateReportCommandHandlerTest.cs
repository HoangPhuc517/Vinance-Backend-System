namespace ExpenseAssistant.Tests.Application.Reports
{
    public class CreateReportCommandHandlerTest : BaseTest
    {
        private readonly CreateReportCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICloudinaryService> _mockCloud;
        private readonly ILogger<CreateReportCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public CreateReportCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _mockCloud = new Mock<ICloudinaryService>();

            _logger = LoggerFactory.CreateLogger<CreateReportCommandHandler>();

            _handler = new CreateReportCommandHandler(
                UnitOfWork,
                _mockUser.Object,
                Mapper,
                _logger,
                _mockCloud.Object
            );
        }

        private IFormFile CreateFakeFile(string name = "test.pdf", string content = "Hello world")
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, bytes.Length, "file", name)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };
        }

        private async Task<ReportType> CreateRealReportTypeAsync(string name = "TypeA")
        {
            var rp = ReportTypeFactory.CreateWithName(name);
            await Context.AddAsync(rp);
            await SaveAndClearAsync();
            return rp;
        }

        // ------------------------------------------------------------------------
        // CASE 1 — SUCCESS WITHOUT FILE
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateReport_WhenValid_NoFile()
        {
            var type = await CreateRealReportTypeAsync();

            var req = new ReportRequest
            {
                Title = "Test Title",
                Content = "Test Content",
                ReportTypeId = type.Id,
                AttachmentFile = null
            };

            var cmd = new CreateReportCommand(req);

            var id = await _handler.Handle(cmd, default);

            id.Should().NotBe(Guid.Empty);

            var report = await Context.Set<Report>().FirstOrDefaultAsync(x => x.Id == id);

            report.Should().NotBeNull();
            report!.Title.Should().Be(req.Title);
            report.Content.Should().Be(req.Content);
            report.ReportTypeId.Should().Be(type.Id);
            report.UserId.Should().Be(_userId);
            report.Attachment.Should().BeNull();
        }

        // ------------------------------------------------------------------------
        // CASE 2 — SUCCESS WITH FILE UPLOAD
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUploadFile_WhenAttachmentProvided()
        {
            var type = await CreateRealReportTypeAsync();

            var file = CreateFakeFile();

            _mockCloud.Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                      .ReturnsAsync("https://cloudinary.com/file.pdf");

            var req = new ReportRequest
            {
                Title = "Has File",
                Content = "Content here",
                ReportTypeId = type.Id,
                AttachmentFile = file
            };

            var cmd = new CreateReportCommand(req);

            var id = await _handler.Handle(cmd, default);

            var report = await Context.Set<Report>().FirstOrDefaultAsync(x => x.Id == id);

            report.Should().NotBeNull();
            report!.Attachment.Should().Be("https://cloudinary.com/file.pdf");
        }

        // ------------------------------------------------------------------------
        // CASE 3 — USER NULL → 401 
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var type = await CreateRealReportTypeAsync();

            var req = new ReportRequest
            {
                Title = "Unauthorized",
                Content = "Content",
                ReportTypeId = type.Id
            };

            var cmd = new CreateReportCommand(req);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // ------------------------------------------------------------------------
        // CASE 4 — UPLOAD FAIL → .pdf, .doc, .docx, .xls, .xlsx, .csv, .txt, .zip
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenAttachmentFormatInvalid()
        {
            // ARRANGE
            var type = await CreateRealReportTypeAsync();

            var invalidFile = new FormFile(
                baseStream: new MemoryStream(new byte[] { 1, 2, 3 }),
                baseStreamOffset: 0,
                length: 3,
                name: "file",
                fileName: "virus.exe"
            )
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/octet-stream"
            };

            _mockCloud
                .Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                .ThrowsAsync(new BaseException(
                    StatusCodes.Status400BadRequest,
                    "Unsupported file type '.exe'. Supported types are: .pdf, .doc, .docx, .xls, .xlsx, .csv, .txt, .zip"
                ));

            var req = new ReportRequest
            {
                Title = "Invalid",
                Content = "Should fail",
                ReportTypeId = type.Id,
                AttachmentFile = invalidFile
            };

            var cmd = new CreateReportCommand(req);

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage!.ToString().Should().Contain("Unsupported file type");
        }

        // ------------------------------------------------------------------------
        // CASE 5 — SAVE DB FAIL → DELETE FILE MỚI
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteNewFile_WhenDbSaveFails()
        {
            var type = await CreateRealReportTypeAsync();

            var file = CreateFakeFile();

            _mockCloud
                .Setup(x => x.UploadAttachmentAsync(It.IsAny<IFormFile>()))
                .ReturnsAsync("https://cloudinary.com/new-file.pdf");

            _mockCloud
                .Setup(x => x.DeleteFileAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.GetRepository<Report>())
                   .Returns(UnitOfWork.GetRepository<Report>());
            uowMock.Setup(x => x.GetRepository<ReportType>())
                   .Returns(UnitOfWork.GetRepository<ReportType>());

            uowMock.Setup(x => x.SaveAsync())
                   .ThrowsAsync(new Exception("DB SAVE FAILED"));

            var handler = new CreateReportCommandHandler(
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

            var cmd = new CreateReportCommand(req);

            await Assert.ThrowsAsync<Exception>(() => handler.Handle(cmd, default));

            _mockCloud.Verify(
                x => x.DeleteFileAsync("https://cloudinary.com/new-file.pdf"),
                Times.Once
            );
        }
    }
}
