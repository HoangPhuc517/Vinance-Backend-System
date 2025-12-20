namespace ExpenseAssistant.Application.DTOs.Responses.WalletTypes
{
    public class WalletTypeResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
		public string Code { get; set; } = string.Empty;
	}
}
