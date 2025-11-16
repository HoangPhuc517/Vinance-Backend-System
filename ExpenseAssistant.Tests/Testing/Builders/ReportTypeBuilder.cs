using ExpenseAssistant.Tests.Testing.Builders.Base;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class ReportTypeBuilder : BaseEntityBuilder<ReportType>
	{
		public ReportTypeBuilder()
		{
			Entity = new ReportType
			{
				Name = "Test Report Type",
				Description = "Test Description"
			};
		}

		public ReportTypeBuilder WithName(string name)
		{
			Entity.Name = name;
			return this;
		}

		public ReportTypeBuilder WithDescription(string description)
		{
			Entity.Description = description;
			return this;
		}

		public override ReportType Build() => Entity;
	}
}

