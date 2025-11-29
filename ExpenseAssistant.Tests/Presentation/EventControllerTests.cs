using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Tests.Presentation
{
    public class EventControllerTests
    {
        private readonly Mock<ISender> _mockSender;
        private readonly EventController _controller;

        public EventControllerTests()
        {
            _mockSender = new Mock<ISender>();
            _controller = new EventController(_mockSender.Object);
        }

        [Fact]
        public async Task CreateEvent_ReturnsGuid()
        {
            var request = new EventRequest { /* điền dữ liệu mẫu */ };
            var expectedGuid = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<CreateEventCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedGuid);

            var result = await _controller.CreateEvent(request);

            var okResult = Assert.IsType<ActionResult<Guid>>(result);
            Assert.Equal(expectedGuid, okResult.Value);
        }

        [Fact]
        public async Task GetEventList_ReturnsPaginatedList()
        {
            var request = new GetEventListRequest { PageIndex = 1, PageSize = 10 };
            var expectedList = new BasePaginatedList<GetEventResponse>();

            _mockSender.Setup(s => s.Send(It.IsAny<EventListQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedList);

            var result = await _controller.GetEventList(request);

            var okResult = Assert.IsType<ActionResult<BasePaginatedList<GetEventResponse>>>(result);
            Assert.Equal(expectedList, okResult.Value);
        }

        [Fact]
        public async Task GetEventDetail_ReturnsEventDetail()
        {
            var eventId = Guid.NewGuid();
            var expectedDetail = new GetEventDetailResponse { Id = eventId, Name = "Detail Event" };

            _mockSender.Setup(s => s.Send(It.IsAny<EventDetailQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedDetail);

            var result = await _controller.GetEventDetail(eventId);

            var okResult = Assert.IsType<ActionResult<GetEventDetailResponse>>(result);
            Assert.Equal(expectedDetail, okResult.Value);
        }

        [Fact]
        public async Task UpdateEvent_ReturnsTrue()
        {
            var eventId = Guid.NewGuid();
            var request = new EventRequest { /* điền dữ liệu mẫu */ };
            var isDelete = true;

            _mockSender.Setup(s => s.Send(It.IsAny<UpdateEventCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            var result = await _controller.UpdateEvent(eventId, request, isDelete);

            var okResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(okResult.Value);
        }

        [Fact]
        public async Task DeleteEvent_ReturnsTrue()
        {
            var eventId = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<DeleteEventCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            var result = await _controller.DeleteEvent(eventId);

            var okResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(okResult.Value);
        }

        [Fact]
        public async Task CompleteEvent_ReturnsTrue()
        {
            var eventId = Guid.NewGuid();

            _mockSender.Setup(s => s.Send(It.IsAny<CompleteEventCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

            var result = await _controller.CompleteEvent(eventId);

            var okResult = Assert.IsType<ActionResult<bool>>(result);
            Assert.True(okResult.Value);
        }
    }
}
