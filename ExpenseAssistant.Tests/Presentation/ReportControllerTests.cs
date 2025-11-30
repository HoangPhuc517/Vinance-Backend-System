namespace ExpenseAssistant.Tests.Presentation
{
    public class ReportControllerTests
    {
        private readonly Mock<ISender> _sender;
        private readonly ReportController _controller;

        public ReportControllerTests()
        {
            _sender = new Mock<ISender>();
            _controller = new ReportController(_sender.Object);
        }

        // ---------------------------------------------------------
        // 1. GET REPORTS
        // ---------------------------------------------------------
        [Fact]
        public async Task GetReportsAsync_ReturnsOk()
        {
            var request = new GetReportRequest();
            var expected = new BasePaginatedList<ReportResponse>();

            _sender.Setup(x => x.Send(It.IsAny<ReportQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetReportsAsync(request);

            Assert.Equal(expected, result.Value);
            _sender.Verify(x => x.Send(It.IsAny<ReportQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 2. CREATE REPORT
        // ---------------------------------------------------------
        [Fact]
        public async Task CreateReportAsync_ReturnsGuid()
        {
            var req = new ReportRequest();
            var expected = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<CreateReportCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.CreateReportAsync(req);

            Assert.Equal(expected, result);
            _sender.Verify(x => x.Send(It.IsAny<CreateReportCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 3. UPDATE REPORT
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdateReportAsync_ReturnsNoContent()
        {
            var id = Guid.NewGuid();
            var request = new ReportRequest();

            _sender.Setup(x => x.Send(It.IsAny<UpdateReportCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.UpdateReportAsync(id, request);

            Assert.IsType<NoContentResult>(result);
            _sender.Verify(x =>
                x.Send(It.Is<UpdateReportCommand>(cmd => cmd.Id == id), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 4. DELETE REPORT
        // ---------------------------------------------------------
        [Fact]
        public async Task DeleteReportAsync_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<DeleteReportCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.DeleteReportAsync(id);

            Assert.IsType<NoContentResult>(result);
            _sender.Verify(x =>
                x.Send(It.Is<DeleteReportCommand>(cmd => cmd.ReportId == id), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 5. DELETE ATTACHMENT
        // ---------------------------------------------------------
        [Fact]
        public async Task DeleteAttachmentReportAsync_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<DeleteAttachmentReportCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.DeleteAttachmentReportAsync(id);

            Assert.IsType<NoContentResult>(result);
            _sender.Verify(x =>
                x.Send(It.Is<DeleteAttachmentReportCommand>(cmd => cmd.ReportId == id), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 6. REPLY REPORT (ADMIN)
        // ---------------------------------------------------------
        [Fact]
        public async Task ReplyReportAsync_ReturnsNoContent()
        {
            var req = new ReplyReportRequest();

            _sender.Setup(x => x.Send(It.IsAny<ReplyReportCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.ReplyReporAsync(req);

            Assert.IsType<NoContentResult>(result);
            _sender.Verify(x => x.Send(It.IsAny<ReplyReportCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 7. CREATE REPORT TYPE (ADMIN)
        // ---------------------------------------------------------
        [Fact]
        public async Task CreateReportTypeAsync_ReturnsGuid()
        {
            var req = new ReportTypeRequest();
            var expected = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<CreateReportTypeCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.CreateReportTypeAsync(req);

            Assert.Equal(expected, result);
            _sender.Verify(x => x.Send(It.IsAny<CreateReportTypeCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 8. UPDATE REPORT TYPE (ADMIN)
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdateReportTypeAsync_ReturnsNoContent()
        {
            var id = Guid.NewGuid();
            var req = new ReportTypeRequest();

            _sender.Setup(x => x.Send(It.IsAny<UpdateReportTypeCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.UpdateReportTypeAsync(id, req);

            Assert.IsType<NoContentResult>(result);
            _sender.Verify(x =>
                x.Send(It.Is<UpdateReportTypeCommand>(cmd => cmd.Id == id), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 9. DELETE REPORT TYPE (ADMIN)
        // ---------------------------------------------------------
        [Fact]
        public async Task DeleteReportTypeAsync_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<DeleteReportTypeCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.DeleteReportTypeAsync(id);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x =>
                x.Send(It.Is<DeleteReportTypeCommand>(cmd => cmd.Id == id), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 10. GET REPORT TYPE (PAGINATED)
        // ---------------------------------------------------------
        [Fact]
        public async Task GetReportTypeAsync_ReturnsOk()
        {
            var request = new GetReportTypeRequest();
            var expected = new BasePaginatedList<ReportTypeResponse>();

            _sender.Setup(x => x.Send(It.IsAny<ReportTypeQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.DeleteReportTypeAsync(request);

            Assert.Equal(expected, result.Value);
            _sender.Verify(x => x.Send(It.IsAny<ReportTypeQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
