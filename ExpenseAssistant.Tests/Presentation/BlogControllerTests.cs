using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Tests.Presentation
{
    public class BlogControllerTests
    {
        private readonly Mock<ISender> _senderMock;
        private readonly BlogController _controller;

        public BlogControllerTests()
        {
            _senderMock = new Mock<ISender>();
            _controller = new BlogController(_senderMock.Object);
        }

        [Fact]
        public async Task CreateBlog_ShouldReturnGuid()
        {
            // Arrange
            var request = new BlogRequest();
            var expectedId = Guid.NewGuid();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<CreateBlogCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expectedId);

            // Act
            var result = await _controller.CreateBlog(request);

            // Assert
            result.Value.Should().Be(expectedId);
        }

        [Fact]
        public async Task GetBlogDetail_ShouldReturnResult()
        {
            // Arrange
            var id = Guid.NewGuid();
            var expected = new GetBlogDetailResponse();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<BlogDetailQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expected);

            // Act
            var result = await _controller.GetBlogDetail(id);

            // Assert
            result.Value.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task GetListBlog_ShouldReturnPaginatedList()
        {
            // Arrange
            var request = new FilterBlogRequest();
            var expected = new BasePaginatedList<GetListBlogResponse>();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<BlogListQuery>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(expected);

            // Act
            var result = await _controller.GetListBlog(request);

            // Assert
            result.Value.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task UpdateBlog_ShouldReturnTrue()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new BlogRequest();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<UpdateBlogCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateBlog(id, request);

            // Assert
            result.Value.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteBlog_ShouldReturnTrue()
        {
            // Arrange
            var id = Guid.NewGuid();

            _senderMock.Setup(x =>
                x.Send(It.IsAny<DeleteBlogCommand>(), It.IsAny<CancellationToken>())
            ).ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteBlog(id);

            // Assert
            result.Value.Should().BeTrue();
        }
    }
}
