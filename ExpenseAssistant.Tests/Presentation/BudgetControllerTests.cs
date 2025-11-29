namespace ExpenseAssistant.Tests.Presentation
{
    public class BudgetControllerTests
    {
        private readonly Mock<ISender> _senderMock;
        private readonly BudgetController _controller;

        public BudgetControllerTests()
        {
            _senderMock = MockingHelper.CreateMock<ISender>();
            _controller = new BudgetController(_senderMock.Object);
        }

        [Fact]
        public async Task CreateBudgtet_ShouldReturnGuid()
        {
            // Arrange
            var request = new BudgetRequest();
            var isReplace = true;
            var expectedId = Guid.NewGuid();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<CreateBudgetCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedId);

            // Act
            var result = await _controller.CreateBudgtet(request, isReplace);

            // Assert
            result.Value.Should().Be(expectedId);
        }

        [Fact]
        public async Task GetListDateRange_ShouldReturnList()
        {
            var expected = new List<GetBudgetDateRangeResponse>();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<BudgetDateRangeListQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expected);

            var result = await _controller.GetListDateRange();

            result.Value.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task FilterBudget_ShouldReturnResult()
        {
            var request = new GetListBudgetRequest();
            var expected = new GetListBudgetResponse();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<BudgetListQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expected);

            var result = await _controller.FilterBudget(request);

            result.Value.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task GetBudgetDetail_ShouldReturnResult()
        {
            var id = Guid.NewGuid();
            var expected = new GetBudgetDetailResponse();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<BudgetDetailQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expected);

            var result = await _controller.GetBudgetDetail(id);

            result.Value.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task UpdateBudget_ShouldReturnTrue()
        {
            var id = Guid.NewGuid();
            var request = new BudgetRequest();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<UpdateBudgetCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(true);

            var result = await _controller.UpdateBudget(id, request);

            result.Value.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteBudget_ShouldReturnTrue()
        {
            var id = Guid.NewGuid();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<DeleteBudgetCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(true);

            var result = await _controller.DeleteBudget(id);

            result.Value.Should().BeTrue();
        }
    }
}
