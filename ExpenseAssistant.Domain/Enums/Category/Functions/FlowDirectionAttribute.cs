namespace ExpenseAssistant.Domain.Enums.Category.Functions
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class FlowDirectionAttribute : Attribute
    {
        public FlowDirection Direction { get; }

        public FlowDirectionAttribute(FlowDirection direction)
        {
            Direction = direction;
        }
    }

    public enum FlowDirection
    {
        Income,
        Expense,
        Nore
    }

}
