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
            _unitOfWork.BeginTransaction();
            try
            {
                var now = DateTimeOffset.UtcNow;
                var periodicTransactions = await _unitOfWork.GetRepository<PeriodicTransaction>()
                    .Entities
                    .Where(p => p.TransactionDate.Date == now.Date && !p.DeletedTime.HasValue && p.IsActive)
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

                    // Kiểm tra và cập nhật số lần lặp lại hiện tại
                    if (transaction.NumberOfRepetitions != null)
                    {
                        transaction.CurrentRepetitionCount += 1;
                        if (transaction.CurrentRepetitionCount >= transaction.NumberOfRepetitions)
                        {
                            transaction.IsActive = false;
                            break;
                        }
                    }

                    // Cập nhập transaction date tiếp theo 
                    var nextTransactionDate = transaction.TransactionDate;
                    if (transaction.TypeOfPeriod == TypeOfPeriodEnum.Daily.ToString())
                    {
                        nextTransactionDate = nextTransactionDate.AddDays(transaction.NumberOfPeriods);
                    }
                    else if (transaction.TypeOfPeriod == TypeOfPeriodEnum.Weekly.ToString())
                    {
                        var nowVN = now.ToOffset(TimeSpan.FromHours(7)); // Chuyển đổi sang giờ VN
                        var transactionDayOfWeeks = transaction.DayOfWeeks.OrderBy(d => d);
                        nextTransactionDate = GetNextMultiWeeklyDate(nowVN, transactionDayOfWeeks, transaction.NumberOfPeriods);
                    }
                    else if (transaction.TypeOfPeriod == TypeOfPeriodEnum.Monthly.ToString())
                    {
                        nextTransactionDate = nextTransactionDate.AddMonths(transaction.NumberOfPeriods);
                    }
                    else if (transaction.TypeOfPeriod == TypeOfPeriodEnum.Yearly.ToString())
                    {
                        nextTransactionDate = nextTransactionDate.AddYears(transaction.NumberOfPeriods);
                    }

                    // Kiểm trả EndDate nếu có
                    if (transaction.EndDate != null && nextTransactionDate > transaction.EndDate)
                    {
                        transaction.IsActive = false;
                        break;
                    }
                    transaction.TransactionDate = nextTransactionDate.ToUniversalTime();
                }

                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "Failed to Check and Update Event Status. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        private DateTimeOffset GetNextMultiWeeklyDate(DateTimeOffset currentDate, IEnumerable<DayOfWeek> dayOfWeeks, int numberOfPeriods)
        {
            if (dayOfWeeks == null || !dayOfWeeks.Any())
                throw new ArgumentException("dayOfWeeks must contain at least one element");

            // Sắp xếp các ngày trong tuần, VD: [Monday, Friday, Sunday] -> [Sunday, Monday, Friday]
            var ordered = dayOfWeeks.OrderBy(d => d).ToList();
            var todayDow = currentDate.DayOfWeek; // VD: today = Friday

            // Tìm index của today(Friday) => index = 2
            var idx = ordered.FindIndex(d => d == todayDow);

            // Tìm index của ngày tiếp theo trong danh sách
            var nextIdx = (idx + 1) % ordered.Count; // nextIdx = (2 + 1) % 3 = 0
            var nextDow = ordered[nextIdx]; // nextDow = ordered[0] => Sunday

            if (nextIdx > idx) // cùng tuần (theo lịch US)
            {
                var daysToAdd = (int)nextDow - (int)todayDow;
                return currentDate.Date.AddDays(daysToAdd);
            }
            else // khác tuần (theo lịch US)
            {
                int daysToAdd;
                // theo lịch VN: today = Friday(5), nextDow = Sunday(0), numberOfPeriods = 1
                if (nextDow == DayOfWeek.Sunday)
                {
                    daysToAdd = 7 - (int)todayDow; // daysToAdd = 7 - 5 = 2
                }
                else
                {
                    daysToAdd = (7 * numberOfPeriods) - ((int)todayDow - (int)nextDow); // daysToAdd = (7 * 1) - (5 - 0) = 2
                }
                return currentDate.Date.AddDays(daysToAdd);
            }
        }
    }
}
