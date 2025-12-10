using Microsoft.AspNetCore.Mvc;

namespace ExpenseAssistant.Tests.Presentation
{
    public class DebtControllerTests
    {
        private readonly Mock<ISender> _mockSender;
        private readonly DebtController _controller;

        public DebtControllerTests()
        {
            _mockSender = new Mock<ISender>();
            _controller = new DebtController(_mockSender.Object);
        }

        [Fact]
        public async Task CreateDebt_ReturnsGuid()
        {
            var request = new CreateDebtRequest();
            var expected = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<CreateDebtCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expected);

            var result = await _controller.CreateDebt(request);

            var actionResult = Assert.IsType<ActionResult<Guid>>(result);
            Assert.Equal(expected, actionResult.Value);
        }

        [Fact]
        public async Task CreateDebtTransaction_ReturnsGuid()
        {
            var request = new CreateDebtTransactionRequest();
            var expected = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<CreateDebtTransactionCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expected);

            var result = await _controller.CreateDebtTransaction(request);

            var actionResult = Assert.IsType<ActionResult<Guid>>(result);
            Assert.Equal(expected, actionResult.Value);
        }

        [Fact]
        public async Task GetDebts_ReturnsList()
        {
            var request = new GetListDebtRequest();
            var expected = new GetListDebtResponse();

            _mockSender.Setup(s => s.Send(It.IsAny<DebtListQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expected);

            var result = await _controller.GetDebts(request);

            var actionResult = Assert.IsType<ActionResult<GetListDebtResponse>>(result);
            Assert.Equal(expected, actionResult.Value);
        }

        [Fact]
        public async Task GetDebtDetail_ReturnsDetail()
        {
            var id = Guid.NewGuid();
            var expected = new GetDebtDetailResponse();

            _mockSender.Setup(s => s.Send(It.IsAny<DebtDetailQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expected);

            var result = await _controller.GetDebtDetail(id, null);

            var actionResult = Assert.IsType<ActionResult<GetDebtDetailResponse>>(result);
            Assert.Equal(expected, actionResult.Value);
        }

        [Fact]
        public async Task GetDebtTransactions_ReturnsPaginatedList()
        {
            var id = Guid.NewGuid();
            var expected = new BasePaginatedList<ExpenseListResponse>
            {
                Items = new List<ExpenseListResponse>
                {
                    new ExpenseListResponse()
                }
            };

            _mockSender.Setup(s => s.Send(It.IsAny<DebtTransactionListQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expected);

            var result = await _controller.GetDebtTransactions(id, 1, 10);

            var actionResult = Assert.IsType<ActionResult<BasePaginatedList<ExpenseListResponse>>>(result);
            Assert.Equal(expected, actionResult.Value);
        }

        [Fact]
        public async Task UpdateDebt_ReturnsTrue()
        {
            var id = Guid.NewGuid();
            var request = new UpdateDebtRequest();

            _mockSender.Setup(s => s.Send(It.IsAny<UpdateDebtCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            var result = await _controller.UpdateDebt(id, request);

            var actionResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(actionResult.Value);
        }

        [Fact]
        public async Task DeleteDebt_ReturnsTrue()
        {
            var id = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<DeleteDebtCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            var result = await _controller.DeleteDebt(id);

            var actionResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(actionResult.Value);
        }
    }
}
