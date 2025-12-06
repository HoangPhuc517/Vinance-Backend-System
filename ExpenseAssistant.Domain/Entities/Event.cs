using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Domain.Entities
{
    public class Event : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public string? Note { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string Status { get; set; } = EventStatus.NotStarted.ToString();

        public Guid UserId { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<EventMember> EventMembers { get; set; } = new List<EventMember>();
    }
}
