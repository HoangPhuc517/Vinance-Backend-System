
using ExpenseAssistant.Tests.Testing.Builders.Base;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class SystemConfigBuilder : BaseEntityBuilder<SystemConfig>
	{
		public SystemConfigBuilder()
		{
			Entity = new SystemConfig
			{
				Key = "test.key",
				Value = "test-value",
				ValueType = "string",
				Category = "General",
				Description = "Test Description"
			};
		}

		public SystemConfigBuilder WithKey(string key)
		{
			Entity.Key = key;
			return this;
		}

		public SystemConfigBuilder WithValue(string value)
		{
			Entity.Value = value;
			return this;
		}

		public SystemConfigBuilder WithValueType(string valueType)
		{
			Entity.ValueType = valueType;
			return this;
		}

		public SystemConfigBuilder WithCategory(string category)
		{
			Entity.Category = category;
			return this;
		}

		public SystemConfigBuilder WithDescription(string description)
		{
			Entity.Description = description;
			return this;
		}

		public override SystemConfig Build() => Entity;
	}
}

