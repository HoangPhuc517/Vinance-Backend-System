namespace ExpenseAssistant.Application.Queries.WalletTypes
{
    public class WalletTypeQuery : IRequest<List<WalletTypeResponse>>
    {
        public string? Code { get; set; }
        public WalletTypeQuery(string? code)
        {
            Code = code;
        }
    }
}
