namespace ExpenseAssistant.Tests.Presentation
{
    public class AdminControllerTest
    {
        private readonly Mock<ISender> _sender;
        private readonly Mock<IConfigSystemUtil> _config;
        private readonly AdminController _controller;

        public AdminControllerTest()
        {
            _sender = new Mock<ISender>();
            _config = new Mock<IConfigSystemUtil>();
            _controller = new AdminController(_sender.Object, _config.Object);
        }

        // ---------------------------------------------------------
        // 1. GET SYSTEM CONFIG LIST
        // ---------------------------------------------------------
        [Fact]
        public async Task GetSystemConfigList_ReturnsOk()
        {
            var request = new GetSystemConfigRequest();
            var expected = new BasePaginatedList<SystemConfigResponse>();

            _sender.Setup(x => x.Send(It.IsAny<SystemConfigsQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetSystemConfigListAsync(request);

            // result là ActionResult<T> → lấy Result (ActionResult)
            var ok = Assert.IsType<OkObjectResult>(result.Result);

            Assert.Equal(expected, ok.Value);

            _sender.Verify(x => x.Send(It.IsAny<SystemConfigsQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 2. CREATE SYSTEM CONFIG
        // ---------------------------------------------------------
        [Fact]
        public async Task CreateSystemConfig_ReturnsNoContent()
        {
            var request = new SystemConfigRequest();

            _sender.Setup(x => x.Send(It.IsAny<CreateSystemConfigCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.FromResult(Unit.Value));

            var result = await _controller.CreateSystemConfigAsync(request);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x => x.Send(It.IsAny<CreateSystemConfigCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 3. UPDATE SYSTEM CONFIG
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdateSystemConfig_ReturnsNoContent()
        {
            var key = "TestKey";
            var value = "TestValue";

            _sender.Setup(x => x.Send(It.IsAny<UpdateSystemConfigCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.FromResult(Unit.Value));

            var result = await _controller.UpdateSystemConfigAsync(key, value);

            Assert.IsType<NoContentResult>(result);

            _sender.Verify(x => x.Send(It.IsAny<UpdateSystemConfigCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 4. SET MAINTENANCE MODE
        // ---------------------------------------------------------
        [Fact]
        public async Task SetMaintenance_ReturnsOk()
        {
            _config.Setup(x => x.SetAsync("SystemMaintenanceMode", "true"))
                   .Returns(Task.CompletedTask);

            var result = await _controller.SetMaintenance(true);

            var ok = Assert.IsType<OkObjectResult>(result);

            // Convert anonymous object to dictionary
            var body = ok.Value!
                         .GetType()
                         .GetProperties()
                         .ToDictionary(p => p.Name, p => p.GetValue(ok.Value));

            Assert.True((bool)body["success"]);
            Assert.Equal("Hệ thống đang bảo trì", body["message"]);

            _config.Verify(x => x.SetAsync("SystemMaintenanceMode", "true"), Times.Once);
        }
    }
}
