namespace ExpenseAssistant.Tests.Application.ReportTypes
{
    public class CreateReportTypeCommandHandlerTest : BaseTest
    {
        private readonly CreateReportTypeCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<CreateReportTypeCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public CreateReportTypeCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _logger = LoggerFactory.CreateLogger<CreateReportTypeCommandHandler>();

            _handler = new CreateReportTypeCommandHandler(
                UnitOfWork,
                _logger,
                Mapper
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateReportType_WhenValid()
        {
            var req = new ReportTypeRequest { Name = "Monthly", Description = "Monthly report" };
            var command = new CreateReportTypeCommand(req);

            var id = await _handler.Handle(command, default);

            id.Should().NotBe(Guid.Empty);

            var created = await Context.ReportTypes.FirstOrDefaultAsync(_ => _.Id == id, default);
            created.Should().NotBeNull();
            created!.Name.Should().Be(req.Name);
            created.Description.Should().Be(req.Description);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateName()
        {
            var existing = ReportTypeFactory.CreateWithName("Duplicate");
            await Context.AddAsync(existing);
            await SaveAndClearAsync();

            var req = new ReportTypeRequest { Name = "Duplicate", Description = "desc" };
            var command = new CreateReportTypeCommand(req);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status409Conflict);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageAlreadyReportTypeName);
        }
    }
}
