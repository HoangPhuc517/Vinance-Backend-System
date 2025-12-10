namespace ExpenseAssistant.Application.DTOs.Responses.EventMember
{
    public class MemberShareResponse
    {
        public decimal TotalExpense { get; set; }
        public decimal AverageExpense { get; set; }
        public List<MemberInEvent> Members { get; set; } = new List<MemberInEvent>();
    }

    public class MemberInEvent
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public decimal TotalPersonExpense { get; set; } = 0;
        public List<MemberDebt> DebtList { get; set; } = new List<MemberDebt>();
    }


    public class MemberDebt
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
    }

    public class PaymentObligationDTO
    {
        public Guid PayerId { get; set; }
        public Guid RecipientId { get; set; }
        public decimal Amount { get; set; }
    }
}
