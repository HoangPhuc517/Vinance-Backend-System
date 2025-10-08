using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class PersonalCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }

        public Guid? ParentId { get; set; }

        public Guid? DefaultParentId { get; set; }
        public Guid UserId { get; set; }

        public PersonalCategory? Parent { get; set; }
        public ICollection<PersonalCategory> Children { get; set; } = new List<PersonalCategory>();
        public DefaultCategory? DefaultParent { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    }
}
