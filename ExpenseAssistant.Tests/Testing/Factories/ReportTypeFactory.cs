namespace ExpenseAssistant.Tests.Testing.Factories
{
    public static class ReportTypeFactory
    {
        public static ReportType CreateDefault(
            string name = "Test Report Type",
            string description = "Test Description")
        {
            return new ReportTypeBuilder()
                .WithName(name)
                .WithDescription(description)
                .Build();
        }

        public static ReportType CreateWithName(string name)
        {
            return new ReportTypeBuilder()
                .WithName(name)
                .Build();
        }

        public static ReportType CreateWithDescription(string description)
        {
            return new ReportTypeBuilder()
                .WithDescription(description)
                .Build();
        }

        public static List<ReportType> CreateMany(int count)
        {
            var list = new List<ReportType>();
            for (int i = 0; i < count; i++)
            {
                list.Add(new ReportTypeBuilder()
                    .WithName($"ReportType_{i}")
                    .WithDescription($"Description_{i}")
                    .Build());
            }
            return list;
        }
    }
}
