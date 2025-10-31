using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Currency : BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal ExchangeRate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
