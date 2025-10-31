using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Invoice : BaseEntity
    {
        public byte[] ImageByte { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string AESKey { get; set; } = null!;
        public double SizeNumberKb { get; set; }
        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; } = null!;
    }
}
