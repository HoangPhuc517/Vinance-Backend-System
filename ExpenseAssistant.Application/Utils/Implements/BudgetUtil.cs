using ExpenseAssistant.Domain.Enums.Budget;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class BudgetUtil(ILogger<BudgetUtil> logger, IUnitOfWork unitOfWork, TimeProvider timeProvider, IFirebaseService firebaseService, ICategoryUtil categoryUtil) : IBudgetUtil
    {
        private ILogger<BudgetUtil> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private TimeProvider TimeProvider => timeProvider;
        private IFirebaseService FirebaseService => firebaseService;
        private ICategoryUtil CategoryUtil => categoryUtil;

        public async Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckBudgetAsync(TransactionCreatedEvent transaction)
        {
            var budget = await UnitOfWork.GetRepository<Budget>()
                .Entities
                .Where(b =>
                    b.UserId == transaction.UserId &&
                    b.CategoryId == transaction.CategoryId &&
                    b.StartDate <= transaction.TransactionDate &&
                    b.EndDate >= transaction.TransactionDate &&
                    !b.DeletedTime.HasValue)
                .ToListAsync();

            var notifications = new Dictionary<Guid, string>();
            var users = new List<string>();
            try
            {
                foreach (var b in budget)
                {
                    var oldAmountUsed = b.AmountUsed;
                    b.AmountUsed += transaction.Amount;
                    var message = GenerateBudgetNotificationMessage(b.AmountUsed, b.Amount, oldAmountUsed);
                    if (!string.IsNullOrEmpty(message))
                    {
                        notifications.Add(b.Id, message);
                    }
                }

                if (notifications.Count > 0)
                {
                    users = await UnitOfWork.GetRepository<User>()
                                .Entities
                                .Include(u => u.UserDevices)
                                .Where(u => u.Id == transaction.UserId && !u.DeletedTime.HasValue && u.IsActive)
                                .SelectMany(u => u.UserDevices.Select(d => d.DeviceToken))
                                .ToListAsync();
                }
                await UnitOfWork.SaveAsync();

                return (users, notifications);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get Check and Update Budget. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public async Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckBudgetWhenUpdateTransactionAsync(TransactionUpdatedEvent transaction)
        {
            var budgetOld = await UnitOfWork.GetRepository<Budget>()
                   .Entities
                   .Where(b =>
                       b.UserId == transaction.UserId &&
                       b.CategoryId == transaction.OldCategoryId &&
                       b.StartDate <= transaction.OldTransactionDate &&
                       b.EndDate >= transaction.OldTransactionDate &&
                       !b.DeletedTime.HasValue)
                   .ToListAsync();

            var budgetNew = await UnitOfWork.GetRepository<Budget>()
                .Entities
                .Where(b =>
                    b.UserId == transaction.UserId &&
                    b.CategoryId == transaction.CategoryId &&
                    b.StartDate <= transaction.TransactionDate &&
                    b.EndDate >= transaction.TransactionDate &&
                    !b.DeletedTime.HasValue)
                .ToListAsync();

            try
            {
                var notifications = new Dictionary<Guid, string>();
                var users = new List<string>();
                if (transaction.CategoryId != transaction.OldCategoryId)
                {
                    // Hoàn tiền budget cũ
                    foreach (var b in budgetOld)
                    {
                        b.AmountUsed -= transaction.OldAmount;
                    }

                    foreach (var b in budgetNew)
                    {
                        var oldAmountUsed = b.AmountUsed;
                        b.AmountUsed += transaction.Amount;
                        var message = GenerateBudgetNotificationMessage(b.AmountUsed, b.Amount, oldAmountUsed);
                        if (!string.IsNullOrEmpty(message))
                        {
                            notifications.Add(b.Id, message);
                        }
                    }
                }
                else // cùng category
                {
                    if (transaction.TransactionDate != transaction.OldTransactionDate)
                    {
                        // Hoàn tiền budget cũ
                        foreach (var b in budgetOld)
                        {
                            b.AmountUsed -= transaction.OldAmount;
                        }

                        foreach (var b in budgetNew)
                        {
                            var oldAmountUsed = b.AmountUsed + transaction.OldAmount;
                            b.AmountUsed += transaction.Amount;
                            var message = GenerateBudgetNotificationMessage(b.AmountUsed, b.Amount, oldAmountUsed);
                            if (!string.IsNullOrEmpty(message))
                            {
                                notifications.Add(b.Id, message);
                            }
                        }
                    }
                    else
                    {
                        var amountDiff = transaction.Amount - transaction.OldAmount;
                        foreach (var b in budgetNew)
                        {
                            var oldAmountUsed = b.AmountUsed;
                            b.AmountUsed += amountDiff;
                            var message = GenerateBudgetNotificationMessage(b.AmountUsed, b.Amount, oldAmountUsed);
                            if (!string.IsNullOrEmpty(message))
                            {
                                notifications.Add(b.Id, message);
                            }
                        }
                    }
                }

                if (notifications.Count > 0)
                {
                    users = await UnitOfWork.GetRepository<User>()
                                .Entities
                                .Include(u => u.UserDevices)
                                .Where(u => u.Id == transaction.UserId && !u.DeletedTime.HasValue && u.IsActive)
                                .SelectMany(u => u.UserDevices.Select(d => d.DeviceToken))
                                .ToListAsync();
                }
                await UnitOfWork.SaveAsync();

                return (users, notifications);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get Check and Update Budget. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = TimeProvider.GetUtcNow();
                var cultureInfo = new System.Globalization.CultureInfo("vi-VN");
                var endBudgets = await UnitOfWork.GetRepository<Budget>()
                    .Entities
                    .Where(b => 
                        b.EndDate < now && 
                        b.Status != BudgetStatus.Completed.ToString() &&
                        !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var budget in endBudgets)
                {
                    budget.Status = BudgetStatus.Completed.ToString();
                    var budgetCategory = await CategoryUtil.GetCategoryAsync(budget.CategoryId);
                    if (budget.Amount > budget.AmountUsed)
                    {
                        var amountDiff = budget.Amount - budget.AmountUsed;
                        await SendBudgetNotification
                        (
                            id: budget.UserId,
                            title: $"Ngân sách {budgetCategory.Name} đã kết thúc",
                            message: $"Bạn chi tiêu ít hơn {amountDiff.ToString("N0", cultureInfo)}đ so với dự kiến. Hãy tiếp tục phát huy nhé!",
                            budgetId: budget.Id
                        );
                    }
                    else if (budget.Amount < budget.AmountUsed)
                    {
                        var amountDiff = budget.AmountUsed - budget.Amount;
                        await SendBudgetNotification
                        (
                            id: budget.UserId,
                            title: $"Ngân sách {budgetCategory.Name} đã kết thúc",
                            message: $"Bạn chi tiêu nhiều hơn {amountDiff.ToString("N0", cultureInfo)}đ so với dự kiến. Hãy xem lại các khoản mục chi tiêu để điều chỉnh nhé.",
                            budgetId: budget.Id
                        );
                    } 
                    else
                    {
                        await SendBudgetNotification
                        (
                            id: budget.UserId,
                            title: $"Ngân sách {budgetCategory.Name} đã kết thúc",
                            message: "Tuyệt vời! Bạn đã bám sát 100% ngân sách dự kiến. Một kế hoạch quản lý tài chính hoàn hảo!",
                            budgetId: budget.Id
                        );
                    }
                }

                var startBudgets = await UnitOfWork.GetRepository<Budget>()
                    .Entities
                    .Where(b => 
                        b.StartDate <= now && 
                        b.EndDate >= now &&
                        b.Status != BudgetStatus.Active.ToString() &&
                        !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var budget in startBudgets)
                {
                    budget.Status = BudgetStatus.Active.ToString();
                    var budgetCategory = await CategoryUtil.GetCategoryAsync(budget.CategoryId);
                    await SendBudgetNotification
                    (
                        id: budget.UserId,
                        title: $"Ngân sách {budgetCategory.Name} đã bắt đầu",
                        message: $"Ngân sách {budgetCategory.Name} trị giá {budget.Amount.ToString("N0", cultureInfo)}đ đã bắt đầu tính từ hôm nay. Cùng quản lý chi tiêu thật tốt nhé!",
                        budgetId: budget.Id
                    );
                }

                await UnitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to Check and Update Budget Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public static string GenerateBudgetNotificationMessage(decimal amoutUsed, decimal amout, decimal oldAmountUsed)
        {
            if (amoutUsed >= amout && oldAmountUsed < amout)
            {
                return "Bạn đã chi tiêu vượt quá ngân sách.";
            }
            else if (amoutUsed >= amout * 0.8m && oldAmountUsed < amout * 0.8m)
            {
                return "Bạn sắp chi tiêu vượt quá ngân sách rồi!";
            }
            else if (amoutUsed >= amout * 0.5m && oldAmountUsed < amout * 0.5m)
            {
                return "Bạn đã chi tiêu được nửa ngân sách.";
            }

            return string.Empty;
        }

        public async Task SendBudgetNotification(Guid id, string title, string message, Guid budgetId)
        {
            var deviceTokens = await UnitOfWork.GetRepository<UserDevice>()
                .Entities
                .Where(d => 
                    d.UserId == id &&
                    !d.DeletedTime.HasValue)
                .Select(d => d.DeviceToken)
                .ToListAsync();

            if (!deviceTokens.Any())
                return;

            var sendTasks = deviceTokens
                .Select(token =>
                    FirebaseService.SendNotificationAsync(
                        token,
                        title,
                        message,
                        new Dictionary<string, string>
                        {
                            ["budgetId"] = budgetId.ToString()
                        }));

            await Task.WhenAll(sendTasks);
        }
    }
}
