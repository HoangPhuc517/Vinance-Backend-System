namespace ExpenseAssistant.Tests.Application.Account
{
    public class AccountDetailQueryHandlerTest : BaseTest
    {
        private readonly AccountDetailQueryHandler _handler;
        private readonly ILogger<AccountDetailQueryHandler> _logger;
        private readonly Mock<IUserContextService> _userContext;

        private readonly Guid _userId = Guid.NewGuid();

        public AccountDetailQueryHandlerTest()
        {
            _logger = LoggerFactory.CreateLogger<AccountDetailQueryHandler>();

            _userContext = new Mock<IUserContextService>();
            _userContext.Setup(x => x.GetUserId())
                        .Returns(_userId);

            _handler = new AccountDetailQueryHandler(
                UnitOfWork, 
                Mapper,
                _logger,
                _userContext.Object);
        }

        // ------------------------------------------------------------------------
        // CASE 1 — Get user successful
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShoudlGetUserSuccessfull()
        {
            var user = UserFactory.CreateDefault(_userId);
            var userProfile = new UserProfile
            {
                DOB = DateTimeOffset.UtcNow,
                Gender = "Male",
                Salary = 10000000,
                Location = "Hồ Chí Minh City",
                Job = "Software Enginer",
                UserId = user.Id,
            };

            await Context.Users.AddAsync(user);
            await Context.UserProfiles.AddAsync(userProfile);
            await Context.SaveChangesAsync();

            var query = new AccountDetailQurery();
            var result = await _handler.Handle(query, default);

            result.Should().NotBeNull();
            result.Id.Should().Be(_userId);
            result.Location.Should().Be(userProfile.Location);
        }

        // ------------------------------------------------------------------------
        // CASE 2 — USER NULL - 401
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShoudlThrow_WhenUserIsNull()
        {
            _userContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var query = new AccountDetailQurery();
            Func<Task> action = () => _handler.Handle(query, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }


        // ------------------------------------------------------------------------
        // CASE 3 — USER NOT FOUND
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShoudlThrow_UserNotFound()
        {
            var query = new AccountDetailQurery();
            Func<Task> action = () => _handler.Handle(query, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }
    }
}
