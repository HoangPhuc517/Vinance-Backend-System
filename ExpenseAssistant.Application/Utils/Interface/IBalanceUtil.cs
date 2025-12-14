namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IBalanceUtil
    {
        Task AdjustBalanceAsync(Guid userId, decimal number, BalanceEnum sign);
        Task AdjustBalanceForWalletAsync(Guid walletId, decimal number, BalanceEnum sign);
    }
}
