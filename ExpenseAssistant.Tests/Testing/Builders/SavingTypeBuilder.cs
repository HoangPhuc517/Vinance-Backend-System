using ExpenseAssistant.Domain.Enums.SavingType;
using ExpenseAssistant.Tests.Testing.Builders.Base;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class SavingTypeBuilder : BaseEntityBuilder<SavingType>
	{
		public SavingTypeBuilder()
		{
			Entity = new SavingType
			{
				Name = "Test Saving Type",
				Icon = "icon-test",
				Status = SavingTypeStatus.Active.ToString()
			};
		}

		public SavingTypeBuilder WithName(string name)
		{
			Entity.Name = name;
			return this;
		}

		public SavingTypeBuilder WithIcon(string icon)
		{
			Entity.Icon = icon;
			return this;
		}

		public SavingTypeBuilder WithStatus(string status)
		{
			Entity.Status = status;
			return this;
		}

		public override SavingType Build() => Entity;
	}
}

