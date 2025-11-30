using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests.Account;

namespace ExpenseAssistant.Tests.Application.Account
{
    public class UpdateAccountCommandHandlerTest : BaseTest
    {
        private readonly UpdateAccountCommandHandler _handler;
        private readonly Mock<IUserContextService> _userContext;
        private readonly ILogger<UpdateAccountCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();

        public UpdateAccountCommandHandlerTest()
        {
            _logger = CreateLogger<UpdateAccountCommandHandler>();

            _userContext = new Mock<IUserContextService>();
            _userContext.Setup(x => x.GetUserId()).Returns(_userId);

            _handler = new UpdateAccountCommandHandler(
                UnitOfWork,
                Mapper,
                _logger,
                _userContext.Object
            );
        }

        // ------------------------------------------------------------------------
        // CASE 1 — UPDATE SUCCESS
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateUserSuccessfully()
        {
            // Arrange
            var user = UserFactory.CreateDefault(_userId);
            user.Profile = new UserProfile
            {
                UserId = _userId,
                DOB = DateTimeOffset.UtcNow.AddYears(-20),
                Gender = "Male",
                Salary = 5000,
                Location = "Old City",
                Job = "Old Job"
            };

            await Context.Users.AddAsync(user);
            await Context.UserProfiles.AddAsync(user.Profile);
            await Context.SaveChangesAsync();

            // ⭐ CHỤP LẠI GIÁ TRỊ CŨ
            var oldLastUpdated = user.LastUpdatedTime;

            var request = new UpdateAccountRequest
            {
                FullName = "New Name",
                DOB = DateTimeOffset.UtcNow.AddYears(-25),
                Gender = "Female",
                Salary = 100000,
                Location = "HCM City",
                Job = "Software Engineer"
            };

            var command = new UpdateAccountCommand(request);

            // Act
            await _handler.Handle(command, default);
            await Context.SaveChangesAsync();

            // Assert
            var updated = await Context.Users
                .Include(u => u.Profile)
                .FirstAsync(u => u.Id == _userId);

            updated.FullName.Should().Be("New Name");
            updated.Profile.Gender.Should().Be("Female");
            updated.Profile.Location.Should().Be("HCM City");
            updated.Profile.Job.Should().Be("Software Engineer");
            updated.Profile.Salary.Should().Be(100000);

            // ⭐ SO SÁNH VỚI GIÁ TRỊ CŨ (KHÔNG DÙNG user.LastUpdatedTime nữa)
            updated.LastUpdatedTime.Should().NotBe(oldLastUpdated);
        }

        // ------------------------------------------------------------------------
        // CASE 2 — USER ID NULL → 401
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserIdNull()
        {
            _userContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var req = new UpdateAccountRequest
            {
                FullName = "Test",
                DOB = DateTimeOffset.UtcNow,
                Gender = "Male",
                Salary = 1000,
                Location = "City",
                Job = "Dev"
            };

            var cmd = new UpdateAccountCommand(req);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        // ------------------------------------------------------------------------
        // CASE 3 — USER NOT FOUND → 404
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrowNotFound_WhenUserDoesNotExist()
        {
            var req = new UpdateAccountRequest
            {
                FullName = "Test",
                DOB = DateTimeOffset.UtcNow,
                Gender = "Male",
                Salary = 5000,
                Location = "Ha Noi",
                Job = "Tester"
            };

            var cmd = new UpdateAccountCommand(req);

            Func<Task> act = () => _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }

        // ------------------------------------------------------------------------
        // CASE 4 — MAPPING CHECK (control)
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldMapCorrectly()
        {
            // Arrange
            var user = UserFactory.CreateDefault(_userId);

            var profile = new UserProfile
            {
                UserId = _userId,
                DOB = DateTimeOffset.UtcNow,
                Gender = "Other",
                Salary = 0,
                Location = "Nowhere",
                Job = "None"
            };

            user.Profile = profile;

            await Context.Users.AddAsync(user);
            await Context.UserProfiles.AddAsync(profile);
            await Context.SaveChangesAsync();

            var req = new UpdateAccountRequest
            {
                FullName = "Mapping Test",
                DOB = DateTimeOffset.UtcNow.AddYears(-19),
                Gender = "Female",
                Salary = 10000,
                Location = "Da Nang",
                Job = "Designer"
            };

            var command = new UpdateAccountCommand(req);

            // Act
            await _handler.Handle(command, default);
            await Context.SaveChangesAsync();

            // Assert
            var updated = await Context.Users.Include(x => x.Profile).FirstAsync();

            updated.FullName.Should().Be("Mapping Test");
            updated.Profile.Location.Should().Be("Da Nang");
            updated.Profile.Job.Should().Be("Designer");
        }
    }
}