using ExpenseAssistant.Domain.Stores;

namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class CreateWalletRquest
    {
        [Required(ErrorMessage = "Tên ví là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Tên ví không được vượt quá 50 ký tự.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Loại ví là bắt buộc.")]
        public Guid WalletTypeId { get; set; }
        [Required(ErrorMessage = "Loại ví là bắt buộc.")]
        public Guid BankId { get; set; }
    }
}
