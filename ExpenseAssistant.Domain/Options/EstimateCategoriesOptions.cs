namespace ExpenseAssistant.Domain.Options
{
    public class EstimateCategoriesOptions
    {
        public const string SectionName = "EstimateCategories";
        public string Name { get; set; }
        public string Jar { get; set; }
        public double PercentageOfIncome { get; set; }
    }
}
