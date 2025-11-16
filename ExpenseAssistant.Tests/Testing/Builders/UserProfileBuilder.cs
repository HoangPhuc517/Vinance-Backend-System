using ExpenseAssistant.Tests.Testing.Builders.Base;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class UserProfileBuilder : BaseEntityBuilder<UserProfile>
	{
		public UserProfileBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			Entity = new UserProfile
			{
				DOB = now.AddYears(-25),
				Gender = "Male",
				Salary = 10000000,
				Location = "Ho Chi Minh City",
				Job = "Software Developer"
			};
		}

		public UserProfileBuilder WithUserId(Guid userId)
		{
			Entity.UserId = userId;
			return this;
		}

		public UserProfileBuilder WithUser(User user)
		{
			Entity.UserId = user.Id;
			Entity.User = user;
			return this;
		}

		public UserProfileBuilder WithDOB(DateTimeOffset dob)
		{
			Entity.DOB = dob;
			return this;
		}

		public UserProfileBuilder WithGender(string gender)
		{
			Entity.Gender = gender;
			return this;
		}

		public UserProfileBuilder WithSalary(decimal salary)
		{
			Entity.Salary = salary;
			return this;
		}

		public UserProfileBuilder WithLocation(string location)
		{
			Entity.Location = location;
			return this;
		}

		public UserProfileBuilder WithJob(string job)
		{
			Entity.Job = job;
			return this;
		}

		public override UserProfile Build() => Entity;
	}
}

