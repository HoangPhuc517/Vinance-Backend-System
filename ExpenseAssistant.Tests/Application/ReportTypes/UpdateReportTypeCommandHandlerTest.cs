namespace ExpenseAssistant.Tests.Application.ReportTypes
{
    public class UpdateReportTypeCommandHandlerTest : BaseTest
    {
        private readonly UpdateReportTypeCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<UpdateReportTypeCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public UpdateReportTypeCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _logger = LoggerFactory.CreateLogger<UpdateReportTypeCommandHandler>();

            _handler = new UpdateReportTypeCommandHandler(
                UnitOfWork,
                _logger,
                Mapper,
                _mockUser.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenNotFound()
        {
            var req = new ReportTypeRequest { Name = "New", Description = "D" };
            var cmd = new UpdateReportTypeCommand(Guid.NewGuid(), req);

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateName()
        {
            var a = ReportTypeFactory.CreateWithName("A");
            var b = ReportTypeFactory.CreateWithName("B");
            await Context.AddRangeAsync(a, b);
            await SaveAndClearAsync();

            var req = new ReportTypeRequest { Name = "A", Description = "update" };
            var cmd = new UpdateReportTypeCommand(b.Id, req);

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status409Conflict);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageAlreadyReportTypeName);
        }

        [Fact]
        public async Task Handle_ShouldUpdate_WhenValid()
        {
            var item = ReportTypeFactory.CreateWithName("OldName");
            await Context.AddAsync(item);
            await SaveAndClearAsync();

            var req = new ReportTypeRequest
            {
                Name = "NewName",
                Description = "NewDesc"
            };

            var cmd = new UpdateReportTypeCommand(item.Id, req);

            await _handler.Handle(cmd, default);

            var updated = await Context.ReportTypes
                                       .FindAsync(item.Id);

            updated.Should().NotBeNull();
            updated!.Name.Should().Be("NewName");
            updated.Description.Should().Be("NewDesc");
            updated.LastUpdatedTime.Should().NotBe(updated.CreatedTime);
        }


        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var item = ReportTypeFactory.CreateDefault();
            await Context.AddAsync(item);
            await SaveAndClearAsync();

            var req = new ReportTypeRequest { Name = "X", Description = "Y" };
            var cmd = new UpdateReportTypeCommand(item.Id, req);

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }
    }
}
