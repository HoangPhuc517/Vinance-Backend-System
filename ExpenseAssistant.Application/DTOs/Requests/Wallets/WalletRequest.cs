namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class WalletRequest
    {
        [Required(ErrorMessage = "Tên ví là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Tên ví không được vượt quá 50 ký tự.")]
        public string Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số dư không được là số âm.")]
        [BalanceCheck]
        public decimal? Balance { get; set; }

        [Required(ErrorMessage = "Loại ví là bắt buộc.")]
        public Guid WalletTypeId { get; set; }

        public Guid? BankId { get; set; }
    }
}
