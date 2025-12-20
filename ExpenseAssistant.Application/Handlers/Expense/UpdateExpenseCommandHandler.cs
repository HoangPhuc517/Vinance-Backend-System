using ExpenseAssistant.Application.Background;

namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBalanceUtil _balanceUtil;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdateExpenseCommandHandler> _logger;
        private readonly IEventPublisher _eventPublisher;

        public UpdateExpenseCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICategoryUtil categoryLookupService,
            IUserContextService userContextService,
            ILogger<UpdateExpenseCommandHandler> logger,
            IBalanceUtil balanceUtil,
            IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _logger = logger;
            _balanceUtil = balanceUtil;
            _eventPublisher = eventPublisher;
        }

        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();

            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var expense = await _unitOfWork.GetRepository<Transaction>()
                                               .Entities
                                               .FirstOrDefaultAsync(e => e.Id == request.expenseId &&
                                                                        !e.DeletedTime.HasValue,
                                                                         cancellationToken);

                if (expense == null)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                if (expense.UserId != userId)
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);

                var param = request.updateExpenseRequest;

                var newDate = DateTimeHelper.ParseToUtc(param.TransactionDate);

                var now = DateTime.UtcNow;
                var dateNow = DateTimeHelper.ParseToUtc(new DateTimeOffset(now.Year, now.Month, now.Day, 0,0,0, TimeSpan.Zero).ToString("dd/MM/yyyy"));

                if (newDate == null || newDate.Value > dateNow!.Value)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDateTime);
                }

                var wallet = await _unitOfWork.GetRepository<Wallet>()
                                              .Entities
                                              .Include(w => w.WalletType)
                                              .FirstOrDefaultAsync(w => w.Id == expense.WalletId, 
                                                                   cancellationToken);

                // Validate if wallet is not CASH type
                if (wallet!.WalletType.Code != WalletTypeCodeEnum.CASH.ToString() && (expense.Amount != param.Amount || expense.TransactionDate != newDate))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUpdateNonCashInvalid);
                }

                var transactionCategory = await GetTransactionCategory(expense.CategoryId, param.CategoryId, userId.Value);

                // ------------------ HANDLE AMOUNT CHANGE ------------------
                if (expense.Amount != param.Amount || expense.TransactionDate != newDate.Value)
                {
                    var amountDiff = param.Amount - expense.Amount;

                    // ---- EVENT ----
                    if (param.EventId.HasValue)
                    {
                        var eventEntity = await _unitOfWork.GetRepository<Event>()
                                                       .Entities
                                                       .FirstOrDefaultAsync(e => e.Id == param.EventId.Value
                                                                              && e.Status == EventStatus.Active.ToString()
                                                                              && !e.DeletedTime.HasValue,
                                                                           cancellationToken);
                        var isOwner = eventEntity?.UserId == userId;

                        var isMember = await _unitOfWork.GetRepository<EventMember>()
                            .Entities
                            .AnyAsync(em =>
                                em.EventId == param.EventId.Value &&
                                em.UserId == userId &&
                                !em.DeletedTime.HasValue,
                                cancellationToken);

                        if (!isOwner && !isMember)
                        {
                            throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageEventInValid);
                        }

                        if (eventEntity != null)
                        {
                            ValidateDateRange(
                                newDate,
                                expense.TransactionDate,
                                eventEntity.StartDate,
                                eventEntity.EndDate,
                                "Event",
                                eventEntity.Id
                            );

                            expense.EventId = param.EventId;
                        }
                    }

                    // ---- UPDATE BALANCE ----
                    var balanceAction = transactionCategory.Type.GetFlowDirection() == FlowDirection.Income
                        ? BalanceEnum.Plus
                        : BalanceEnum.Minus;

                    await _balanceUtil.AdjustBalanceForWalletAsync(expense.WalletId, amountDiff, balanceAction);
                }

                // ------------------ UPDATE EXPENSE ------------------
                
                var oldAmount = expense.Amount;
                var oldTransactionDate = expense.TransactionDate;
                var oldCategoryId = expense.CategoryId;

                expense.Note = param.Note;
                expense.Amount = param.Amount;
                expense.TransactionDate = newDate!.Value;
                expense.CategoryId = param.CategoryId;
                expense.UpdateModifiedProperties(null, expense.UserId.ToString());

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);

                if (oldAmount != expense.Amount ||
                    oldTransactionDate.Date != expense.TransactionDate.Date ||
                    oldCategoryId != expense.CategoryId)
                {
                    expense.MarkUpdated(oldAmount, oldTransactionDate, oldCategoryId);
                    var domainEvents = expense.DomainEvents.ToList();
                    expense.ClearDomainEvents();

                    await _unitOfWork.SaveAsync();
                    _unitOfWork.CommitTransaction();
                    _eventPublisher.PublishInBackground(domainEvents);

                    return true;
                }
                    
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return true;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                _unitOfWork.RollBack();
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING expense.");
                _unitOfWork.RollBack();
                throw;
            }
        }

        // -------------------- PRIVATE METHOD --------------------
        private void ValidateDateRange(
            DateTimeOffset? newDate,
            DateTimeOffset oldDate,
            DateTimeOffset startDate,
            DateTimeOffset endDate,
            string entityName,
            Guid entityId)
        {
            if (newDate!.Value.Date == oldDate.Date)
                return;

            var newDateOnly = newDate.Value.Date;
            var startDateOnly = startDate.Date;
            var endDateOnly = endDate.Date;

            if (newDateOnly < startDateOnly || newDateOnly > endDateOnly)
            {
                throw new BaseException(
                    StatusCodes.Status400BadRequest,
                    $"Ngày giao dịch phải nằm trong khoảng {DateTimeHelper.ToViDateString(startDate)} - {DateTimeHelper.ToViDateString(endDate)}, vì giao dịch thuộc {entityName}Id:{entityId}"
                );
            }
        }

        private async Task<CategoryLookupResponse> GetTransactionCategory(Guid categoryId, Guid newCategoryId, Guid userId)
        {
            // Lấy danh mục cũ của giao dịch
            var transactionCategory = await _categoryLookupService.GetCategoryAsync(categoryId);

            // Kiểm tra danh mục trong request có phải danh mục mới hay không?
            if (categoryId != newCategoryId)
            {
                // Nếu là danh mục mới, kiểm tra tính hợp lệ của danh mục (có phải loại chi tiêu hay thu nhập hay không)
                if (transactionCategory.Type != CategoryType.Income.ToString() &&
                transactionCategory.Type != CategoryType.Expense.ToString())
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotIncomeOrExpenseCategory);
                }

                var catePerList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);
                var newCategory = catePerList.FirstOrDefault(c => c.Id == newCategoryId);

                // Kiểm tra danh mục mới có tồn tại hay không
                if (newCategory == null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                }

                var checkCategory = transactionCategory.Type != newCategory.Type;

                // Kiểm tra danh mục mới có phải cùng type với danh mục cũ hay không
                if (checkCategory)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotUpdateCategoryNotSameType);
                }

                transactionCategory = newCategory;
            }

            return transactionCategory;
        }
    }
}
