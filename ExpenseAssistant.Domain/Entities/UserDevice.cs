using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class UserDevice : BaseEntity
    {
        public Guid UserId { get; set; }
        public string DeviceToken { get; set; }
        public string DeviceType { get; set; }
        public bool IsActive { get; set; }
        public virtual User User { get; set; }
    }
}
