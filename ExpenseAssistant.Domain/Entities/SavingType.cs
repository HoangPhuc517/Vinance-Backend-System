using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.SavingType;

namespace ExpenseAssistant.Domain.Entities
{
    public class SavingType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Status { get; set; } = SavingTypeStatus.Active.ToString();

        public ICollection<SavingGoal> SavingGoals { get; set; } = new List<SavingGoal>();
    }
}
