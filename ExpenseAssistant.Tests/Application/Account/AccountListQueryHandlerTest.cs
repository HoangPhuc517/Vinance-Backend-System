using ExpenseAssistant.Application.DTOs.Requests.Account;

namespace ExpenseAssistant.Tests.Application.Account
{
    public class AccountListQueryHandlerTest : BaseTest
    {
        private readonly AccountListQueryHandler _handler;
        private readonly ILogger<AccountListQueryHandler> _logger;

        public AccountListQueryHandlerTest()
        {
            _logger = CreateLogger<AccountListQueryHandler>();
            _handler = new AccountListQueryHandler(UnitOfWork, Mapper, _logger);
        }

        // ------------------------------------------------------------------------
        // CASE 1 — BASIC PAGINATION SUCCESS
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnPagedResult_Success()
        {
            var users = UserFactory.CreateMany(12);
            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                PageIndex = 1,
                PageSize = 5
            });

            var result = await _handler.Handle(req, default);

            result.Should().NotBeNull();
            result.Items.Should().HaveCount(5);
            result.TotalItems.Should().Be(12);
            result.TotalPages.Should().Be(3);
        }

        // ------------------------------------------------------------------------
        // CASE 2 — FILTER BY EMAIL CONFIRMED
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilter_ByEmailConfirmed()
        {
            var users = UserFactory.CreateMany(6);
            users[0].EmailConfirmed = true;
            users[1].EmailConfirmed = true;

            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                EmailConfirmed = true
            });

            var result = await _handler.Handle(req, default);

            result.Items.Should().HaveCount(2);
            result.Items.All(u => u.EmailConfirmed == true).Should().BeTrue();
        }

        // ------------------------------------------------------------------------
        // CASE 3 — FILTER BY ACTIVE
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilter_ByIsActive()
        {
            var users = UserFactory.CreateMany(6);
            users.ForEach(u => u.IsActive = false);
            users[0].IsActive = true;
            users[1].IsActive = true;

            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                IsActive = true
            });

            var result = await _handler.Handle(req, default);

            result.Items.Should().HaveCount(2);
            result.Items.All(u => u.IsActive == true).Should().BeTrue();
        }

        // ------------------------------------------------------------------------
        // CASE 4 — FILTER BY TWO FACTOR
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilter_ByTwoFactor()
        {
            var users = UserFactory.CreateMany(5);
            users[2].TwoFactorEnabled = true;
            users[4].TwoFactorEnabled = true;

            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                TwoFactorEnabled = true
            });

            var result = await _handler.Handle(req, default);

            result.Items.Should().HaveCount(2);
        }

        // ------------------------------------------------------------------------
        // CASE 5 — SORT BY FULLNAME ASC
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldSort_ByFullName_ASC()
        {
            var users = new List<User>
            {
                new UserBuilder().WithFullName("Charlie").WithEmail("c@gmail.com").Build(),
                new UserBuilder().WithFullName("Alice").WithEmail("a@gmail.com").Build(),
                new UserBuilder().WithFullName("Bob").WithEmail("b@gmail.com").Build()
            };

            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                SortBy = AccountSortBy.FullName,
                IsDescending = false
            });

            var result = await _handler.Handle(req, default);

            result.Items.First().FullName.Should().Be("Alice");
        }

        // ------------------------------------------------------------------------
        // CASE 6 — SORT BY CREATEDTIME DESC
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldSort_ByCreatedTime_DESC()
        {
            var now = DateTime.UtcNow;

            var user1 = new User
            {
                Id = Guid.NewGuid(),
                Email = "u1@test.com",
                FullName = "User 1",
                CreatedTime = now.AddDays(-30)
            };

            var user2 = new User
            {
                Id = Guid.NewGuid(),
                Email = "u2@test.com",
                FullName = "User 2",
                CreatedTime = now.AddDays(-20)
            };

            var user3 = new User
            {
                Id = Guid.NewGuid(),
                Email = "u3@test.com",
                FullName = "User 3",
                CreatedTime = now.AddDays(-10)
            };

            await Context.AddRangeAsync(user1, user2, user3);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                SortBy = AccountSortBy.CreatedTime,
                IsDescending = true
            });

            // Act
            var result = await _handler.Handle(req, default);

            result.Items.Should().HaveCount(3);

            result.Items[0].Id.Should().Be(user3.Id);
            result.Items[1].Id.Should().Be(user2.Id);
            result.Items[2].Id.Should().Be(user1.Id);
        }

        // ------------------------------------------------------------------------
        // CASE 7 — SEARCH BY KEYWORD (FULLNAME)
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldSearch_ByKeyword()
        {
            var users = new List<User>
            {
                new UserBuilder().WithFullName("Nguyen Van A").WithEmail("a@test.com").Build(),
                new UserBuilder().WithFullName("Le Thi B").WithEmail("b@test.com").Build()
            };

            await Context.Users.AddRangeAsync(users);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest
            {
                Keyword = "Nguyen"
            });

            var result = await _handler.Handle(req, default);

            result.Items.Should().HaveCount(1);
            result.Items.First().FullName.Should().Contain("Nguyen");
        }

        // ------------------------------------------------------------------------
        // CASE 8 — INCLUDE PROFILE CHECK
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldInclude_Profile()
        {
            var userId = Guid.NewGuid();
            var user = UserFactory.CreateDefault(userId);
            var profile = new UserProfile
            {
                UserId = user.Id,
                Gender = "Male",
                Location = "HCMC",
                Job = ""
            };

            await Context.Users.AddAsync(user);
            await Context.UserProfiles.AddAsync(profile);
            await Context.SaveChangesAsync();

            var req = new AccountListQuery(new AccountRequest());

            var result = await _handler.Handle(req, default);

            var item = result.Items.First();
            item.Should().NotBeNull();
            item.Gender.Should().Be("Male");
        }

        // ------------------------------------------------------------------------
        // CASE 9 — EMPTY RESULT SHOULD RETURN EMPTY PAGEDLIST
        // ------------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoUsers()
        {
            var req = new AccountListQuery(new AccountRequest());

            var result = await _handler.Handle(req, default);

            result.Items.Should().BeEmpty();
            result.TotalItems.Should().Be(0);
            result.TotalPages.Should().Be(0);
        }
    }
}
