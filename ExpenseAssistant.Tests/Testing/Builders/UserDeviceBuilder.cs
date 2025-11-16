
using ExpenseAssistant.Tests.Testing.Builders.Base;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class UserDeviceBuilder : BaseEntityBuilder<UserDevice>
	{
		public UserDeviceBuilder()
		{
			Entity = new UserDevice
			{
				DeviceToken = "test-device-token",
				DeviceType = "Android",
				IsActive = true
			};
		}

		public UserDeviceBuilder WithUserId(Guid userId)
		{
			Entity.UserId = userId;
			return this;
		}

		public UserDeviceBuilder WithUser(User user)
		{
			Entity.UserId = user.Id;
			Entity.User = user;
			return this;
		}

		public UserDeviceBuilder WithDeviceToken(string deviceToken)
		{
			Entity.DeviceToken = deviceToken;
			return this;
		}

		public UserDeviceBuilder WithDeviceType(string deviceType)
		{
			Entity.DeviceType = deviceType;
			return this;
		}

		public UserDeviceBuilder WithIsActive(bool isActive)
		{
			Entity.IsActive = isActive;
			return this;
		}

		public override UserDevice Build() => Entity;
	}
}

