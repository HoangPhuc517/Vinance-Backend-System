using ExpenseAssistant.Application.DTOs.Requests.Membership;
using ExpenseAssistant.Application.DTOs.Responses.AdminStatistic;
using ExpenseAssistant.Application.DTOs.Responses.Statistics;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Tests.Presentation
{
    public class AdminStatisticControllerTests
    {
        private readonly Mock<ISender> _mockSender;
        private readonly AdminStatisticController _controller;

        public AdminStatisticControllerTests()
        {
            _mockSender = new Mock<ISender>();
            _controller = new AdminStatisticController(_mockSender.Object);
        }

        [Fact]
        public async Task GetDashboardStatistic_ReturnsOk()
        {
            var expectedResult = new DashboardStatisticResponse();
            _mockSender.Setup(s => s.Send(It.IsAny<DashboardStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetDashboardStatistic(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task GetAdvertiseStatistic_ReturnsOk()
        {
            var expectedResult = new AdvertiseStatisticResponse();
            _mockSender.Setup(s => s.Send(It.IsAny<AdvertiseStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetAdvertiseStatistic(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task GetBlogStatistic_ReturnsOk()
        {
            var expectedResult = new BlogStatisticResponse();
            _mockSender.Setup(s => s.Send(It.IsAny<BlogStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetBlogStatistic(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task GetUserStatistic_ReturnsOk()
        {
            var expectedResult = new UserStatisticResponse();
            _mockSender.Setup(s => s.Send(It.IsAny<UserStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetUserStatistic(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task GetReportStatistic_ReturnsOk()
        {
            var expectedResult = new ReportStatisticResponse();
            _mockSender.Setup(s => s.Send(It.IsAny<ReportStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetReportStatistic(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task GetMembershipStatistic_ReturnsOk()
        {
            var request = new GetMembershipStatisticRequest { PageIndex = 1, PageSize = 10 };
            var expectedResult = new BasePaginatedList<MembershipStatisticResponse>();

            _mockSender.Setup(s => s.Send(It.IsAny<MembershipStatisticQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedResult);

            var result = await _controller.GetMembershipStatistic(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedResult, okResult.Value);
        }
    }
}
