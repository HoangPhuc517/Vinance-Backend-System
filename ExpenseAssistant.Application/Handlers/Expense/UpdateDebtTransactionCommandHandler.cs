namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class UpdateDebtTransactionCommandHandler : IRequestHandler<UpdateDebtTransactionCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBalanceUtil _balanceUtil;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdateDebtTransactionCommandHandler> _logger;

        public UpdateDebtTransactionCommandHandler(
            IUnitOfWork unitOfWork,
            ICategoryUtil categoryLookupService,
            IUserContextService userContextService,
            ILogger<UpdateDebtTransactionCommandHandler> logger,
            IBalanceUtil balanceUtil)
        {
            _unitOfWork = unitOfWork;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _logger = logger;
            _balanceUtil = balanceUtil;
        }

        public async Task<bool> Handle(UpdateDebtTransactionCommand request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();
            if (userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var transaction = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .Include(s => s.Wallet).ThenInclude(w => w.WalletType)
                .FirstOrDefaultAsync(e => e.Id == request.Id && e.UserId == userId && !e.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var updateRequest = request.UpdateDebtTransactionRequest;
            updateRequest.TransactionDate = updateRequest.TransactionDate.ToUniversalTime();
            var currentCategory = await _categoryLookupService.GetCategoryAsync(transaction.CategoryId);

            ValidateBankWalletRules(transaction, updateRequest);

            if (updateRequest.DebtId != null && transaction.DebtId != null && updateRequest.DebtId != transaction.DebtId)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDebtCannotChange);
            }

            _unitOfWork.BeginTransaction();
            try
            {
                var curType = Enum.Parse<CategoryType>(currentCategory.Type);

                switch (curType)
                {
                    // Case 1: Sửa giao dịch tạo nợ (Cho vay / Đi mượn)
                    case CategoryType.Borrow:
                    case CategoryType.Lend:
                        await HandleRootDebtUpdate(transaction, updateRequest, currentCategory, cancellationToken);
                        break;

                    // Case 2: Sửa giao dịch trả nợ (Thu nợ / Trả nợ)
                    case CategoryType.DebtCollection:
                    case CategoryType.Repay:
                        await HandleRepaymentUpdate(transaction, updateRequest, currentCategory);
                        break;

                    // Case 3: Chuyển từ giao dịch Ngân hàng sang Nợ
                    case CategoryType.ReceiveBank:
                    case CategoryType.TransferBank:
                        await HandleBankToDebtConversion(transaction, updateRequest, userId.Value);
                        break;

                    default:
                        break;
                }

                if (transaction.Wallet.WalletType.Code == WalletTypeCodeEnum.CASH.ToString())
                {
                    transaction.Note = updateRequest.Note;
                }
                else
                {
                    transaction.Note = updateRequest.Note;
                }

                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return true;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "Error when update transaction debt: {Message}", ex.Message);
                if (ex is BaseException) throw;
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        // --- Helper Methods ---

        private void ValidateBankWalletRules(Transaction transaction, UpdateDebtTransactionRequest request)
        {
            if (transaction.Wallet.WalletType.Code == WalletTypeCodeEnum.CASH.ToString()) return;

            if (request.TransactionDate.Date != transaction.TransactionDate.Date)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUpdateTransactionDateBankWallet);

            if (request.Amount != transaction.Amount)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUpdateAmountBankWallet);
        }

        private async Task HandleRootDebtUpdate(Transaction transaction, UpdateDebtTransactionRequest request, CategoryLookupResponse currentCategory, CancellationToken cancellationToken)
        {
            // Không được đổi Category (ví dụ từ Mượn -> Trả)
            if (request.CategoryId != null && request.CategoryId != currentCategory.Id)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotUpdateCategoryDebt);

            bool isChangeAmount = request.Amount != transaction.Amount;

            // Kiểm tra xem nợ này đã có ai trả chưa
            if (isChangeAmount)
            {
                var categoriesDebt = await _unitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Where(s =>
                        s.Type == CategoryType.DebtCollection.ToString() ||
                        s.Type == CategoryType.Repay.ToString())
                    .Select(s => s.Id)
                    .ToListAsync(cancellationToken);

                var relatedRepaymentsExist = await _unitOfWork.GetRepository<Transaction>().Entities
                    .AnyAsync(s => s.DebtId == transaction.DebtId
                                   && categoriesDebt.Contains(s.CategoryId)
                                   && !s.DeletedTime.HasValue, cancellationToken);

                if (relatedRepaymentsExist)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUpdateDebtAmountHasPaid);
            }

            if (transaction.Wallet.WalletType.Code == WalletTypeCodeEnum.CASH.ToString())
            {
                transaction.Amount = request.Amount;
                transaction.TransactionDate = request.TransactionDate.ToUniversalTime();
            }

            if (transaction.DebtId.HasValue && isChangeAmount)
            {
                var debt = await _unitOfWork.GetRepository<Debt>().GetByIdAsync(transaction.DebtId.Value);
                if (debt != null)
                {
                    debt.Amount = request.Amount;
                    debt.Remain = request.Amount;
                }
            }
        }

        private async Task HandleRepaymentUpdate(Transaction transaction, UpdateDebtTransactionRequest request, CategoryLookupResponse currentCategory)
        {
            if (request.CategoryId != null && request.CategoryId != currentCategory.Id)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotUpdateCategoryDebt);

            if (request.DebtId == null) return;

            var debt = await _unitOfWork.GetRepository<Debt>().Entities
                .FirstOrDefaultAsync(s => s.Id == request.DebtId && !s.DeletedTime.HasValue);

            if (debt == null) return;

            // --- LOGIC 1: CẬP NHẬT SỐ DƯ NỢ (DEBT REMAIN) ---
            // Xác định số tiền "đã từng" được tính vào nợ này từ transaction cũ
            decimal oldAmountAppliedToDebt = 0;

            if (transaction.DebtId == request.DebtId)
            {
                oldAmountAppliedToDebt = transaction.Amount;
            }
            else if (transaction.DebtId == null)
            {
                oldAmountAppliedToDebt = 0;
            }
            else
            {
                oldAmountAppliedToDebt = 0;
            }

            decimal diffForDebt = oldAmountAppliedToDebt - request.Amount;
            debt.Remain += diffForDebt;


            // --- LOGIC 2: CẬP NHẬT SỐ DƯ VÍ (WALLET BALANCE) ---
            decimal diffForWallet = transaction.Amount - request.Amount;

            if (diffForWallet != 0)
            {
                var balanceType = diffForWallet > 0 ? BalanceEnum.Plus : BalanceEnum.Minus;
                await _balanceUtil.AdjustBalanceForWalletAsync(transaction.WalletId, Math.Abs(diffForWallet), balanceType);
            }

            // --- CẬP NHẬT TRANSACTION ---
            transaction.DebtId = request.DebtId;

            if (transaction.Wallet.WalletType.Code == WalletTypeCodeEnum.CASH.ToString())
            {
                transaction.Amount = request.Amount;
                transaction.TransactionDate = request.TransactionDate.ToUniversalTime();
            }
        }

        private async Task HandleBankToDebtConversion(Transaction transaction, UpdateDebtTransactionRequest request, Guid userId)
        {
            var targetCategory = await _categoryLookupService.GetCategoryAsync(request.CategoryId);
            var targetType = Enum.Parse<CategoryType>(targetCategory.Type);

            if (!IsDebtCategory(targetType))
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            transaction.CategoryId = targetCategory.Id;

            // Nhánh 1: Chuyển thành Tạo nợ mới (Borrow/Lend)
            if (targetType == CategoryType.Borrow || targetType == CategoryType.Lend)
            {
                var newDebt = new Debt
                {
                    UserId = userId,
                    Owner = request.Owner ?? "Unknown",
                    Amount = request.Amount,
                    Remain = request.Amount,
                    EstimateDate = request.EstimateDate?.ToUniversalTime(),
                    Type = targetCategory.Type,
                    IsPaid = false,
                    TransactionId = transaction.Id
                };

                await _unitOfWork.GetRepository<Debt>().InsertAsync(newDebt);

                transaction.DebtId = newDebt.Id; 
                transaction.Debt = newDebt;
            }
            // Nhánh 2: Chuyển thành Trả nợ (Repay/Collection)
            else if ((targetType == CategoryType.DebtCollection || targetType == CategoryType.Repay) && request.DebtId.HasValue)
            {
                var debt = await _unitOfWork.GetRepository<Debt>().GetByIdAsync(request.DebtId.Value);
                if (debt != null)
                {
                    debt.Remain -= request.Amount;
                    transaction.DebtId = debt.Id;
                }
            }
        }

        private bool IsDebtCategory(CategoryType type)
        {
            return type == CategoryType.Borrow || type == CategoryType.Lend ||
                   type == CategoryType.DebtCollection || type == CategoryType.Repay;
        }
    }
}