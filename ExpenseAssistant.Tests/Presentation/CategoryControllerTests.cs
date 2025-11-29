namespace ExpenseAssistant.Tests.Presentation
{
    public class CategoryControllerTests
    {
        private readonly Mock<ISender> _sender;
        private readonly CategoryController _controller;

        public CategoryControllerTests()
        {
            _sender = new Mock<ISender>();
            _controller = new CategoryController(_sender.Object);
        }

        // --------------------
        // Create Default Category
        // --------------------
        [Fact]
        public async Task CreateDefaultCategory_ShouldCallSender_WithCorrectCommand()
        {
            var request = new CreateDefaultCategoryRequest();
            var expectedId = Guid.NewGuid();

            _sender.Setup(s => s.Send(It.IsAny<CreateDefaultCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expectedId);

            var result = await _controller.CreateDefaultCategory(request);

            result.Value.Should().Be(expectedId);

            _sender.Verify(s => s.Send(
                It.Is<CreateDefaultCategoryCommand>(cmd => cmd.createDefaultCategoryRequest == request),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Update Default Category
        // --------------------
        [Fact]
        public async Task UpdateDefaultCategory_ShouldCallSender_WithCorrectCommand()
        {
            var id = Guid.NewGuid();
            var request = new UpdateCategoryRequest();

            _sender.Setup(s => s.Send(It.IsAny<UpdateDefaultCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.UpdateDefaultCategory(id, request);

            result.Value.Should().BeTrue();

            _sender.Verify(s => s.Send(
                It.Is<UpdateDefaultCategoryCommand>(cmd => cmd.Id == id && cmd.updateDefaultCategoryRequest == request),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Delete Default Category
        // --------------------
        [Fact]
        public async Task DeleteDefaultCategory_ShouldCallSender_WithCorrectCommand()
        {
            var id = Guid.NewGuid();

            _sender.Setup(s => s.Send(It.IsAny<DeleteDefaultCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.DeleteDefaultCategory(id);

            result.Value.Should().BeTrue();

            _sender.Verify(s => s.Send(
                It.Is<DeleteDefaultCategoryCommand>(cmd => cmd.Id == id),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Get Default Categories
        // --------------------
        [Fact]
        public async Task GetDefaultCategories_ShouldCallSender_WithCorrectQuery()
        {
            var req = new GetDefaultCategoryListRequest();
            var expected = new BasePaginatedList<DefaultCategoryResponse>();

            _sender.Setup(s => s.Send(It.IsAny<DefaultCategoryQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetDefaultCategories(req);

            result.Value.Should().Be(expected);

            _sender.Verify(s => s.Send(
                It.Is<DefaultCategoryQuery>(q => q.request == req),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Create Personal Category
        // --------------------
        [Fact]
        public async Task CreatePersonalCategory_ShouldCallSender_WithCorrectCommand()
        {
            var request = new CreatePersonalCategoryRequest();
            var newId = Guid.NewGuid();

            _sender.Setup(s => s.Send(It.IsAny<CreatePersonalCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(newId);

            var result = await _controller.CreatePersonalCategory(request);

            result.Value.Should().Be(newId);

            _sender.Verify(s => s.Send(
                It.Is<CreatePersonalCategoryCommand>(cmd => cmd.createPersonalCategoryRequest == request),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Get Personal Parent Categories
        // --------------------
        [Fact]
        public async Task GetPersonalParentCategories_ShouldCallSender_WithCorrectQuery()
        {
            Guid? id = Guid.NewGuid();
            GetCateType? type = GetCateType.Expense;
            string search = "abc";
            bool? isOrder = true;

            var expected = new List<CategoryIsParentResponse>();

            _sender.Setup(s => s.Send(It.IsAny<CategoryIsParentQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetPersonalParentCategories(id, type, search, isOrder);

            result.Should().BeEquivalentTo(expected);

            _sender.Verify(s => s.Send(
                It.Is<CategoryIsParentQuery>(q =>
                    q.CategoryId == id &&
                    q.CategoryType == type &&
                    q.CategoryName == search &&
                    q.IsOrderByTime == isOrder),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Update Personal Category
        // --------------------
        [Fact]
        public async Task UpdatePersonalCategory_ShouldCallSender_WithCorrectCommand()
        {
            var id = Guid.NewGuid();
            var req = new UpdateCategoryRequest();

            _sender.Setup(s => s.Send(It.IsAny<UpdatePersonalCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.UpdatePersonalCategory(id, req);

            result.Value.Should().BeTrue();

            _sender.Verify(s => s.Send(
                It.Is<UpdatePersonalCategoryCommand>(cmd => cmd.Id == id && cmd.Request == req),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // --------------------
        // Delete Personal Category
        // --------------------
        [Fact]
        public async Task DeletePersonalCategory_ShouldCallSender_WithCorrectCommand()
        {
            var id = Guid.NewGuid();

            _sender.Setup(s => s.Send(It.IsAny<DeletePersonalCategoryCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.DeletePersonalCategory(id);

            result.Value.Should().BeTrue();

            _sender.Verify(s => s.Send(
                It.Is<DeletePersonalCategoryCommand>(cmd => cmd.Id == id),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
