namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class GetWalletRequest
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public bool SortByCreatedTimeDesc { get; set; } = false;
    }
}
