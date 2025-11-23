using System.ComponentModel.DataAnnotations;

namespace ExpenseAssistant.Application.DTOs.Requests.SePay
{
    public class SePayLinkBankAccountRequest
    {
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;

        [Required]
        public int BankAccountId { get; set; }
    }
}

