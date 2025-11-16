
namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class UserBuilder
    {
        private readonly User _user;

        public UserBuilder()
        {
            _user = new User
            {
                FullName = "Test User",
                Email = "test@example.com",
                UserName = "testuser",
                IsActive = true,
                Balance = 0,
                CreatedTime = DateTimeOffset.UtcNow,
                LastUpdatedTime = DateTimeOffset.UtcNow
            };
        }

        public UserBuilder WithId(Guid id)
        {
            _user.Id = id;
            return this;
        }

        public UserBuilder WithEmail(string email)
        {
            _user.Email = email;
            _user.UserName = email;
            return this;
        }

        public UserBuilder WithFullName(string fullName)
        {
            _user.FullName = fullName;
            return this;
        }

        public UserBuilder WithBalance(decimal balance)
        {
            _user.Balance = balance;
            return this;
        }

        public UserBuilder WithIsActive(bool isActive)
        {
            _user.IsActive = isActive;
            return this;
        }

        public UserBuilder WithCreatedTime(DateTimeOffset createdTime)
        {
            _user.CreatedTime = createdTime;
            _user.LastUpdatedTime = createdTime;
            return this;
        }

        public User Build() => _user;
    }
}

