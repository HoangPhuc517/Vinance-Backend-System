using ExpenseAssistant.Application.Background;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class PeriodicTransationUtil : IPeriodicTransationUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PeriodicTransationUtil> _logger;
        private readonly TimeProvider _timeProvider;
        private readonly IFirebaseService _firebaseService;
        private readonly IEventPublisher _eventPublisher;
        private readonly IBalanceUtil _balanceUtil;
        private readonly ICategoryUtil _categoryUtil;

        public PeriodicTransationUtil(IUnitOfWork unitOfWork, ILogger<PeriodicTransationUtil> logger, TimeProvider timeProvider, IFirebaseService firebaseService, IEventPublisher eventPublisher, IBalanceUtil balanceUtil, ICategoryUtil categoryUtil)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
            _firebaseService = firebaseService;
            _eventPublisher = eventPublisher;
            _balanceUtil = balanceUtil;
            _categoryUtil = categoryUtil;
        }

        public async Task CheckAndCreateTransaction()
        {
            var now = _timeProvider.GetUtcNow();
            var periodicTransactions = await _unitOfWork.GetRepository<PeriodicTransaction>()
                .Entities
                .Where(p => p.TransactionDate.Date == now.Date && !p.DeletedTime.HasValue && p.IsActive)
                .ToListAsync();

            foreach (var transaction in periodicTransactions)
            {
                var cateOfTran = await _categoryUtil.GetCategoryAsync(transaction.CategoryId);

                var balanceAction = cateOfTran.Type.GetFlowDirection() == FlowDirection.Income
                                                                    ? BalanceEnum.Plus
                                                                    : BalanceEnum.Minus;

                var walletId = await _unitOfWork.GetRepository<Wallet>()
                    .Entities
                    .Where(c => c.UserId == transaction.UserId
                        && c.WalletType.Code == WalletTypeCodeEnum.CASH.ToString()
                        && !c.DeletedTime.HasValue)
                    .Select(c => c.Id)
                    .FirstOrDefaultAsync();

                var newTransaction = new Transaction
                {
                    UserId = transaction.UserId,
                    Amount = transaction.Amount,
                    CategoryId = transaction.CategoryId,
                    TransactionDate = transaction.TransactionDate,
                    WalletId = walletId,
                };


                List<IDomainEvent> domainEvents = null;

                _unitOfWork.BeginTransaction();

                try
                {
                    await _unitOfWork.GetRepository<Transaction>().InsertAsync(newTransaction);
                    await _balanceUtil.AdjustBalanceForWalletAsync(walletId, transaction.Amount, balanceAction);

                    // Kiểm tra và cập nhật số lần lặp lại hiện tại
                    if (transaction.NumberOfRepetitions != null)
                    {
                        transaction.CurrentRepetitionCount += 1;
                        if (transaction.CurrentRepetitionCount >= transaction.NumberOfRepetitions)
                        {
                            transaction.IsActive = false;
                        }
                    }

                    // Cập nhập transaction date tiếp theo 
                    var nextTransactionDate = CalculateNextTransactionDate(now, transaction);


                    // Kiểm trả EndDate nếu có
                    if (transaction.EndDate != null && nextTransactionDate > transaction.EndDate)
                    {
                        transaction.IsActive = false;
                    }

                    var userOffset = transaction.TransactionDate.Offset;
                    var localTime = new DateTimeOffset(nextTransactionDate.Date, userOffset);
                    transaction.TransactionDate = localTime.ToUniversalTime();

                    newTransaction.MarkCreated();
                    domainEvents = newTransaction.DomainEvents.ToList();
                    newTransaction.ClearDomainEvents();
                    await _unitOfWork.SaveAsync();

                    _unitOfWork.CommitTransaction();
                }
                catch (Exception ex)
                {
                    _unitOfWork.RollBack();
                    _logger.LogError(ex, "Lỗi khi tạo giao dịch định kỳ ID: {Id}", transaction.Id);
                    continue;
                }

                if (domainEvents != null)
                {
                    _eventPublisher.PublishInBackground(domainEvents);
                }

                try
                {
                    var userDevices = await _unitOfWork.GetRepository<UserDevice>()
                        .Entities
                        .Where(ud => ud.UserId == transaction.UserId)
                        .ToListAsync();

                    foreach (var device in userDevices)
                    {
                        await _firebaseService.SendNotificationAsync(
                            device.DeviceToken,
                            "Giao dịch định kỳ được tạo",
                            $"Giao dịch định kỳ '{cateOfTran.Name}' của bạn đã được tạo.",
                            new Dictionary<string, string>
                            {
                                ["transactionId"] = newTransaction.Id.ToString()
                            }
                        );
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Giao dịch {Id} đã tạo nhưng gửi thông báo thất bại.", newTransaction.Id);
                }
            }


        }

        public static DateTimeOffset GetNextMultiWeeklyDate(DateTimeOffset currentDate, IEnumerable<DayOfWeek> dayOfWeeks, int numberOfPeriods)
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
            int daysToAdd = 0;

            if (nextIdx > idx && todayDow != 0) // trường hợp trong cùng tuần, hôm nay không phải Chủ Nhật
            {
                daysToAdd = (int)nextDow - (int)todayDow;
            }
            else if (nextIdx > idx && todayDow == 0) // trường hợp hôm nay là Chủ Nhật, ngày tiếp theo là trong tuần kế tiếp
            {
                daysToAdd = (int)nextDow + (7 * (numberOfPeriods - 1)); // daysToAdd = 1 + 7 = 8 (case Monday, Sunday)
            }
            else // khác tuần (theo lịch US)
            {
                // theo lịch VN: today = Friday(5), nextDow = Sunday(0), numberOfPeriods = 1
                if (nextDow == DayOfWeek.Sunday)
                {
                    daysToAdd = 7 - (int)todayDow; // daysToAdd = 7 - 5 = 2
                }
                else
                {
                    daysToAdd = (7 * numberOfPeriods) + (7 - (int)todayDow) + (int)nextDow; // daysToAdd = (7 * 1) + (7 - 5) + 1 = 9 (case Monday, Friday)
                }
            }
            var resultDate = currentDate.Date.AddDays(daysToAdd);
            return new DateTimeOffset(resultDate, currentDate.Offset);
        }

        public static DateTimeOffset CalculateNextTransactionDate(DateTimeOffset now, PeriodicTransaction transaction)
        {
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
                var targetMonth = transaction.TransactionDate.Month;
                var targetYear = transaction.TransactionDate.Year;
                var day = transaction.TransactionDate.Day;
                var offset = transaction.TransactionDate.Offset;

                var found = 0;

                // Tìm tháng hợp lệ tiếp theo (giữ nguyên ngày)
                while (found < transaction.NumberOfPeriods)
                {
                    targetMonth++;

                    if (targetMonth > 12)
                    {
                        targetMonth = 1;
                        targetYear++;
                    }

                    var daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);

                    if (day <= daysInMonth)
                    {
                        found++;
                    }
                }

                nextTransactionDate = new DateTimeOffset(targetYear, targetMonth, day, transaction.TransactionDate.Hour, 0, 0, offset);
            }
            else if (transaction.TypeOfPeriod == TypeOfPeriodEnum.Yearly.ToString())
            {
                var targetYear = transaction.TransactionDate.Year;
                var day = transaction.TransactionDate.Day;
                var month = transaction.TransactionDate.Month;
                var offset = transaction.TransactionDate.Offset;
                var found = 0;

                // Tìm năm hợp lệ tiếp theo (giữ nguyên ngày, tháng)
                while (found < transaction.NumberOfPeriods)
                {
                    targetYear++;

                    if (DateTime.DaysInMonth(targetYear, month) >= day)
                    {
                        found++;
                    }
                }

                nextTransactionDate = new DateTimeOffset(targetYear, month, day, transaction.TransactionDate.Hour, 0, 0, offset);
            }

            return nextTransactionDate;
        }

        //public DateTimeOffset CalculateTransactionDateValid(DateTimeOffset startDate, PeriodicTransaction periodicTransaction)
        //{
        //    DateTimeOffset dateResult = new();

        //    if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Daily.ToString())
        //    {
        //        dateResult = startDate;
        //    }

        //    else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Weekly.ToString())
        //    {
        //        dateResult = GetNextMultiWeeklyDate(startDate, periodicTransaction.DayOfWeeks, periodicTransaction.NumberOfPeriods);
        //    }

        //    else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Monthly.ToString())
        //    {
        //        // 1. Xác định ngày mục tiêu (Ví dụ: Ngày 31)
        //        int targetDay = periodicTransaction.TransactionDate.Day;

        //        // 2. Xác định mốc thời gian để bắt đầu tìm kiếm
        //        // Để tối ưu, nếu StartDate quá xa trong quá khứ, ta bắt đầu xét từ tháng của dateNow luôn
        //        // (Lùi về ngày mùng 1 của tháng hiện tại để tính toán cho dễ)
        //        DateTimeOffset searchDate = periodicTransaction.StartDate;

        //        // Mốc so sánh "Hiện tại" (đưa về đầu ngày để so sánh chính xác)
        //        var nowLimit = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day - 1, 0, 0, 0, TimeSpan.FromHours(0));

        //        // KỸ THUẬT "FAST FORWARD": Nhảy ngay tới tháng hiện tại nếu StartDate đã cũ
        //        if (searchDate < nowLimit)
        //        {
        //            // Bắt đầu xét từ ngày mùng 1 của tháng hiện tại
        //            searchDate = new DateTimeOffset(nowLimit.Year, nowLimit.Month, 1, 0, 0, 0, periodicTransaction.StartDate.Offset);
        //        }

        //        // 3. Vòng lặp tìm kiếm ngày hợp lệ tiếp theo
        //        while (true)
        //        {
        //            int year = searchDate.Year;
        //            int month = searchDate.Month;
        //            int daysInMonth = DateTime.DaysInMonth(year, month);

        //            // KIỂM TRA 1: Tháng này có chứa ngày targetDay không?
        //            // Ví dụ: Target là 31, nhưng tháng 4 chỉ có 30 ngày -> False -> Else
        //            if (targetDay <= daysInMonth)
        //            {
        //                // Tháng này hợp lệ, tạo ngày đích thực sự
        //                dateResult = new DateTimeOffset(year, month, targetDay, 0, 0, 0, periodicTransaction.StartDate.Offset);

        //                // KIỂM TRA 2: Ngày này có nằm trong tương lai (hoặc hôm nay) không?
        //                if (dateResult >= nowLimit)
        //                {
        //                    // TÌM THẤY! Thoát vòng lặp và trả về kết quả
        //                    break;
        //                }
        //            }

        //            // Nếu tháng này không có ngày đó (VD tháng 4), hoặc ngày đó đã trôi qua (VD 31/01 < 15/02)
        //            // -> Chuyển sang ngày mùng 1 của tháng kế tiếp để xét tiếp
        //            searchDate = searchDate.AddMonths(1);
        //        }
        //    }

        //    else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Yearly.ToString())
        //    {
        //        var dateNow = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day - 1, 0, 0, 0, TimeSpan.FromHours(0));

        //        dateResult = new DateTimeOffset(periodicTransaction.StartDate.Year, periodicTransaction.StartDate.Month, periodicTransaction.TransactionDate.Day, 0, 0, 0, TimeSpan.FromHours(0));

        //        if (dateResult < dateNow)
        //        {
        //            dateResult = dateResult.AddYears(1);
        //        }
        //    }
        //    return dateResult;
        //}

        public DateTimeOffset CalculateTransactionDateValid(DateTimeOffset startDate, PeriodicTransaction periodicTransaction)
        {
            // 1. Xác định "Hôm nay" (đưa về 00:00:00 để so sánh chính xác)
            // Lưu ý: Giữ nguyên Offset của startDate để không bị lệch múi giờ
            var nowUtc = DateTime.UtcNow.AddDays(-1);
            var today = new DateTimeOffset(nowUtc.Year, nowUtc.Month, nowUtc.Day, startDate.Hour, startDate.Minute, startDate.Second, startDate.Offset);

            // 2. XÁC ĐỊNH MỐC TÌM KIẾM (QUAN TRỌNG NHẤT)
            // Nếu StartDate tương lai -> Bắt đầu tìm từ StartDate
            // Nếu StartDate quá khứ -> Bắt đầu tìm từ Hôm nay
            var searchBaseDate = (startDate > today) ? startDate : today;

            // --- BẮT ĐẦU TÍNH TOÁN DỰA TRÊN SEARCHBASEDATE ---

            // 1. DAILY: Chạy ngay tại mốc tìm kiếm
            if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Daily.ToString())
            {
                return searchBaseDate;
            }

            // 2. WEEKLY: Tìm thứ phù hợp đầu tiên TÍNH TỪ mốc tìm kiếm
            else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Weekly.ToString())
            {
                return GetFirstWeeklyDate(searchBaseDate, periodicTransaction.DayOfWeeks);
            }

            // 3. MONTHLY: Tìm ngày khớp đầu tiên TÍNH TỪ mốc tìm kiếm
            else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Monthly.ToString())
            {
                int targetDay = periodicTransaction.TransactionDate.Day;

                // Bắt đầu vòng lặp từ tháng của mốc tìm kiếm
                DateTimeOffset currentSearch = searchBaseDate;

                while (true)
                {
                    int daysInMonth = DateTime.DaysInMonth(currentSearch.Year, currentSearch.Month);

                    // Kiểm tra tháng này có ngày targetDay không?
                    if (targetDay <= daysInMonth)
                    {
                        // Tạo ngày ứng viên
                        var candidateDate = new DateTimeOffset(currentSearch.Year, currentSearch.Month, targetDay, 0, 0, 0, startDate.Offset);

                        // KIỂM TRA QUAN TRỌNG:
                        // Ngày tìm thấy phải >= searchBaseDate (tức là >= Hôm nay)
                        // Ví dụ: Hôm nay là 15/02, Target là 05. 
                        // -> Tạo ra 05/02. 05/02 < 15/02 (Sai) -> Loop tiếp sang tháng sau.
                        if (candidateDate >= searchBaseDate)
                        {
                            return candidateDate;
                        }
                    }

                    // Sang tháng sau. Reset về ngày mùng 1 để đảm bảo an toàn.
                    currentSearch = new DateTimeOffset(currentSearch.Year, currentSearch.Month, 1, 0, 0, 0, startDate.Offset).AddMonths(1);
                }
            }

            // 4. YEARLY: Tìm ngày/tháng đầu tiên TÍNH TỪ mốc tìm kiếm
            else if (periodicTransaction.TypeOfPeriod == TypeOfPeriodEnum.Yearly.ToString())
            {
                int targetDay = periodicTransaction.TransactionDate.Day;
                int targetMonth = periodicTransaction.TransactionDate.Month; // Lấy tháng theo StartDate gốc

                // Bắt đầu từ năm của mốc tìm kiếm
                int searchYear = searchBaseDate.Year;

                while (true)
                {
                    int daysInMonth = DateTime.DaysInMonth(searchYear, targetMonth);

                    if (targetDay <= daysInMonth)
                    {
                        var candidateDate = new DateTimeOffset(searchYear, targetMonth, targetDay, 0, 0, 0, startDate.Offset);

                        // Kiểm tra phải >= searchBaseDate (>= Hôm nay)
                        if (candidateDate >= searchBaseDate)
                        {
                            return candidateDate;
                        }
                    }
                    // Tăng năm
                    searchYear++;
                }
            }

            return searchBaseDate;
        }

        // --- HÀM WEEKLY ĐÃ SỬA LỖI LỆCH NGÀY ---
        public static DateTimeOffset GetFirstWeeklyDate(DateTimeOffset fromDateUtc, IEnumerable<DayOfWeek> selectedDays)
        {
            if (selectedDays == null || !selectedDays.Any())
                throw new ArgumentException("Phải chọn ít nhất một thứ trong tuần");

            // 1. Định nghĩa Offset Việt Nam (+7)
            // Bạn có thể lấy từ config hoặc const global, ở đây mình hardcode cho dễ hiểu
            var vietnamOffset = TimeSpan.FromHours(7);

            // 2. Convert mốc thời gian UTC sang giờ Việt Nam để lấy đúng "Thứ"
            // Ví dụ: UTC là 09/12 lúc 17:00 (Thứ 3) -> Sang VN là 10/12 lúc 00:00 (Thứ 4)
            var currentDateVn = fromDateUtc.ToOffset(vietnamOffset);

            // Quét 7 ngày tới
            for (int i = 0; i < 7; i++)
            {
                // 3. Kiểm tra DayOfWeek dựa trên giờ VIỆT NAM
                if (selectedDays.Contains(currentDateVn.DayOfWeek))
                {
                    // 4. Nếu khớp -> Trả về kết quả (Convert ngược lại UTC để lưu DB)
                    return currentDateVn.ToUniversalTime();
                }

                // Tăng 1 ngày (trên giờ VN)
                currentDateVn = currentDateVn.AddDays(1);
            }

            return fromDateUtc;
        }
    }
}
