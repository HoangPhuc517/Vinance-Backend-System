namespace ExpenseAssistant.Domain.Enums.Category.Functions
{
    public static class CategoryTypeExtensions
    {
        public static FlowDirection GetFlowDirection(this CategoryType categoryType)
        {
            var memberInfo = typeof(CategoryType).GetMember(categoryType.ToString()).FirstOrDefault();
            var attribute = memberInfo?.GetCustomAttributes(typeof(FlowDirectionAttribute), false)
                                      .FirstOrDefault() as FlowDirectionAttribute;

            return attribute?.Direction ?? FlowDirection.Expense;
        }

    public static FlowDirection GetFlowDirection(this string categoryTypeString)
        {
            if (Enum.TryParse<CategoryType>(categoryTypeString, true, out var categoryType))
                return categoryType.GetFlowDirection();

            return FlowDirection.Expense;
        }
    }
}
