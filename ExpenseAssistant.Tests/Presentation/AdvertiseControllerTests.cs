
namespace ExpenseAssistant.Tests.Presentation
{
    public class AdvertiseControllerTests
    {
        private readonly Mock<ISender> _senderMock;
        private readonly AdvertiseController _controller;

        public AdvertiseControllerTests()
        {
            _senderMock = MockingHelper.CreateMock<ISender>();
            _controller = new AdvertiseController(_senderMock.Object);
        }


        [Fact]
        public async Task GetAdvertiseList_ShouldReturnOk()
        {
            // Arrange
            var filter = new FilterAdvertiseRequest();
            var expectedResult = new BasePaginatedList<GetAdvertiseListResponse>();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<AdvertiseListQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetAdvertiseList(filter, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task ShowAdsForUser_ShouldReturnOk()
        {
            var expectedResult = new List<ShowAdsForUserResponse>();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<ShowAdsForUserQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            var result = await _controller.ShowAdsForUser(CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task CreateAdvertise_ShouldReturnOk()
        {
            var request = new CreateAdvertiseRequest();
            var expectedResult = Guid.NewGuid();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<CreateAdvertiseCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            var result = await _controller.CreateAdvertise(request, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task UpdateAdvertise_ShouldReturnOk()
        {
            var id = Guid.NewGuid();
            var request = new UpdateAdvertiseRequest();
            var expectedResult = true;

            _senderMock.Setup(x =>
                x.Send(It.IsAny<UpdateAdvertiseCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            var result = await _controller.UpdateAdvertise(id, request, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task DeleteAdvertise_ShouldReturnOk()
        {
            var id = Guid.NewGuid();
            var expectedResult = true;

            _senderMock.Setup(x =>
                x.Send(It.IsAny<DeleteAdvertiseCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            var result = await _controller.DeleteAdvertise(id, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task ChangeStatusAdvertise_ShouldReturnOk()
        {
            var request = new ChangeStatusAdvertiseRequest();
            var expectedResult = true;

            _senderMock.Setup(x =>
                x.Send(It.IsAny<ChangeStatusAdvertiseCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedResult);

            var result = await _controller.ChangeStatusAdvertise(request, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task IncrementClickCount_ShouldReturnRedirect()
        {
            var id = Guid.NewGuid();
            var redirectUrl = "https://google.com";

            _senderMock.Setup(x =>
                x.Send(It.IsAny<UserClickLinkCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(redirectUrl);

            var result = await _controller.IncrementClickCount(id, CancellationToken.None);

            var redirectResult = Assert.IsType<RedirectResult>(result);

            Assert.Equal(redirectUrl, redirectResult.Url);
        }
    }
}
