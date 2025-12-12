namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IPeriodicTransationUtil
    {
        Task CheckAndCreateTransaction();
        DateTimeOffset CalculateTransactionDateValid(DateTimeOffset startDate, PeriodicTransaction periodicTransaction);
    }
}
