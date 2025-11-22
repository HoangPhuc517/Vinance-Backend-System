namespace ExpenseAssistant.Tests.Application.ReportTypes
{
    public class DeleteReportTypeCommandHandlerTest : BaseTest
    {
        private readonly DeleteReportTypeCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<DeleteReportTypeCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public DeleteReportTypeCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _logger = LoggerFactory.CreateLogger<DeleteReportTypeCommandHandler>();

            _handler = new DeleteReportTypeCommandHandler(
                UnitOfWork,
                _logger,
                _mockUser.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var cmd = new DeleteReportTypeCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenNotFound()
        {
            var cmd = new DeleteReportTypeCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }

        [Fact]
        public async Task Handle_ShouldSoftDelete_WhenValid()
        {
            var item = ReportTypeFactory.CreateDefault();
            await Context.AddAsync(item);
            await SaveAndClearAsync();

            var cmd = new DeleteReportTypeCommand(item.Id);

            await _handler.Handle(cmd, default);

            var deleted = await Context.ReportTypes.FindAsync(item.Id);
            deleted!.DeletedTime.Should().NotBeNull();
            deleted!.DeletedBy.Should().NotBeNull();
        }
    }
}
