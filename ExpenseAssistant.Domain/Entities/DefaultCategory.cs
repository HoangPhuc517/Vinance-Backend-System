using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class DefaultCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }

        public Guid? ParentId { get; set; }

        public DefaultCategory? Parent { get; set; }
        public ICollection<DefaultCategory> Children { get; set; } = new List<DefaultCategory>();
        public ICollection<PersonalCategory> PersonalCategories { get; set; } = new List<PersonalCategory>();
        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    }
}
