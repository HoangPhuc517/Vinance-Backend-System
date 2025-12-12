using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class EventMember : BaseEntity
    {
        public DateTimeOffset JoinDate { get; set; } = DateTimeOffset.Now;
        public Guid UserId { get; set; }
        public Guid EventId { get; set; }
        public User User { get; set; } 
        public Event Event { get; set; }
    }
}
