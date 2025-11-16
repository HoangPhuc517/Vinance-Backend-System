using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public string? Description { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
