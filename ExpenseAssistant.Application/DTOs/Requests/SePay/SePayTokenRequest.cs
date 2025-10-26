namespace ExpenseAssistant.Application.DTOs.Requests.SePay
{
    public class SePayTokenRequest
    {
        public string Code { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
    }
}
