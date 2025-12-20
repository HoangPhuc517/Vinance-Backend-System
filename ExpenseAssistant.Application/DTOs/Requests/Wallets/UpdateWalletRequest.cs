namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class UpdateWalletRequest
    {
        [Required(ErrorMessage = "Tên ví là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Tên ví không được vượt quá 50 ký tự.")]
        public string Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số dư không được là số âm.")]
        public decimal? Balance { get; set; }
    }
}
