namespace ExpenseAssistant.Tests.Presentation
{
    public class PeriodicTransactionControllerTests
    {
        private readonly Mock<ISender> _sender;
        private readonly PeriodicTransactionController _controller;

        public PeriodicTransactionControllerTests()
        {
            _sender = new Mock<ISender>();
            _controller = new PeriodicTransactionController(_sender.Object);
        }

        // ---------------------------------------------------------
        // 1. GET PAGINATION
        // ---------------------------------------------------------
        [Fact]
        public async Task GetPaggingPeriodicAsync_ReturnsOk_WithData()
        {
            var request = new GetPeriodicTransactionRequest();
            var expected = new BasePaginatedList<PeriodicTransactionResponse>();

            _sender.Setup(x => x.Send(It.IsAny<PeriodicTransactionQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetPaggingPeriodicAsync(request);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);

            _sender.Verify(x => x.Send(It.IsAny<PeriodicTransactionQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 2. CREATE PERIODIC
        // ---------------------------------------------------------
        [Fact]
        public async Task CreatePeriodicTransaction_ReturnsNoContent()
        {
            var request = new PeriodicTransactionRequest();

            _sender.Setup(x => x.Send(It.IsAny<CreatePeriodicTransactionCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.CreatePeriodicTransaction(request);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x =>
                x.Send(It.IsAny<CreatePeriodicTransactionCommand>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // ---------------------------------------------------------
        // 3. UPDATE PERIODIC
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdatePeriodicTransaction_ReturnsNoContent()
        {
            Guid id = Guid.NewGuid();
            var request = new UpdatePeriodicRequest();

            _sender.Setup(x => x.Send(It.IsAny<UpdatePeriodicTransactionCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.UpdatePeriodicTransaction(id, request);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x =>
                x.Send(It.Is<UpdatePeriodicTransactionCommand>(cmd => cmd.Id == id),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // ---------------------------------------------------------
        // 4. DELETE PERIODIC
        // ---------------------------------------------------------
        [Fact]
        public async Task DeletePeriodicTransaction_ReturnsNoContent()
        {
            Guid id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<DeletePeriodicTransactionCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var result = await _controller.DeletePeriodicTransaction(id);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x =>
                x.Send(It.Is<DeletePeriodicTransactionCommand>(cmd => cmd.Id == id),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
