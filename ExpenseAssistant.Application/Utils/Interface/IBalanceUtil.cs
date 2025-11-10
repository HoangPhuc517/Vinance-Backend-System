namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IBalanceUtil
    {
        Task AdjustBalanceAsync(Guid userId, decimal number, BalanceEnum sign);
    }
}
