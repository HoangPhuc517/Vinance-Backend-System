namespace ExpenseAssistant.Application.DTOs.Requests.WalletTypes
{
    public class WalletTypeRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
