using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.Advertise;

namespace ExpenseAssistant.Domain.Entities
{
    public class Advertise : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string RedirectUrl { get; set; } = null!;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string Status { get; set; } = AdvertiseStatus.Active.ToString();
        public int ClickCount { get; set; } = 0;
    }
}
