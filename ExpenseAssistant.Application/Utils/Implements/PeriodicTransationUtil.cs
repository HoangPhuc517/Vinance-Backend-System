using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class PeriodicTransationUtil : IPeriodicTransationUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PeriodicTransationUtil> _logger;
        public PeriodicTransationUtil(IUnitOfWork unitOfWork, ILogger<PeriodicTransationUtil> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task CheckAndCreateTransaction()
        {
            try
            {
                var now = DateTime.UtcNow;
                var periodicTransactions = await _unitOfWork.GetRepository<PeriodicTransaction>()
                    .Entities
                    .Where(p => p.TransactionDate == now && !p.DeletedTime.HasValue && p.IsActive)
                    .ToListAsync();

                foreach (var transaction in periodicTransactions)
                {
                    var newTransaction = new Transaction
                    {
                        UserId = transaction.UserId,
                        Amount = transaction.Amount,
                        CategoryId = transaction.CategoryId,
                        TransactionDate = transaction.TransactionDate,
                    };

                    await _unitOfWork.GetRepository<Transaction>().InsertAsync(newTransaction);

                    // Update next transaction date

                    var nextTransactionDate = transaction.TransactionDate;
                    //if (transaction.TypeOfPeriod == PeriodType.Daily)
                    //{
                    //    nextTransactionDate = nextTransactionDate.AddDays(transaction.NumberOfPeriods);
                    //}
                    //else if (transaction.TypeOfPeriod == PeriodType.Weekly)
                    //{
                    //    foreach (var dayOfWeek in transaction.DayOfWeek)
                    //    {
                    //        if (now.DayOfWeek < dayOfWeek)
                    //        {
                    //            nextTransactionDate = nextTransactionDate.AddDays((int)dayOfWeek - (int)now.DayOfWeek);
                    //            break;
                    //        }
                    //    }
                    //    nextTransactionDate = nextTransactionDate.AddDays(7 * transaction.NumberOfPeriods);
                    //}
                    //else if (transaction.TypeOfPeriod == PeriodType.Monthly)
                    //{
                    //    nextTransactionDate = nextTransactionDate.AddMonths(transaction.NumberOfPeriods);
                    //}
                    //else if (transaction.TypeOfPeriod == PeriodType.Yearly)
                    //{
                    //    nextTransactionDate = nextTransactionDate.AddYears(transaction.NumberOfPeriods);
                    //}

                    transaction.TransactionDate = nextTransactionDate;
                }


                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Event Status. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
