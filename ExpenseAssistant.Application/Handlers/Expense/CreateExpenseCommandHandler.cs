using ExpenseAssistant.Application.Background;
using System.Globalization;

namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Guid>
    {
        private readonly ILogger<CreateExpenseCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IBalanceUtil _balanceUtil;
        private readonly IEventPublisher _eventPublisher;

        public CreateExpenseCommandHandler(ILogger<CreateExpenseCommandHandler> logger,
            IUserContextService userContextService,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ICategoryUtil categoryLookupService,
            IBalanceUtil balanceUtil,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _userContextService = userContextService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _categoryLookupService = categoryLookupService;
            _balanceUtil = balanceUtil;
            _eventPublisher = eventPublisher;
        }

        public async Task<Guid> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {

                var param = request.createExpenseRequest;


                DateTime utcNow = DateTime.UtcNow;

                TimeZoneInfo vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

                DateTime todayVn = TimeZoneInfo.ConvertTimeFromUtc(utcNow, vnTimeZone).Date;

                DateTime dateValidate = DateTime.ParseExact(
                    param.TransactionDate,
                    "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture
                );

                if (dateValidate > todayVn)
                {
                    throw new Exception("Ngày giao dịch không được lớn hơn ngày hiện tại.");
                }


                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                if (param.EventId.HasValue && param.SavingGoalId.HasValue)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageOnlyEventOrSaving);
                }

                var catePerList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);

                var cateOfTran = catePerList.FirstOrDefault(c => c.Id == param.CategoryId);
                if (cateOfTran is null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                }

                var transactionDate = DateTimeHelper.ParseToUtc(param.TransactionDate);

                if (param.EventId.HasValue)
                {
                    var eventEntity = await _unitOfWork.GetRepository<Event>()
                                                       .Entities
                                                       .FirstOrDefaultAsync(e => e.Id == param.EventId.Value 
                                                                              && e.Status == EventStatus.Active.ToString()
                                                                              && !e.DeletedTime.HasValue, 
                                                                           cancellationToken);
                    
                    if (eventEntity is null ||
                        transactionDate < eventEntity.StartDate ||
                        transactionDate > eventEntity.EndDate)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageEventInValid);
                    }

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

                }

                if (param.SavingGoalId.HasValue)
                {
                    if (cateOfTran.Type != CategoryType.TransferBank.ToString())
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCategoryNotSavingType);
                    }

                    var savingGoalEntity = await _unitOfWork.GetRepository<SavingGoal>()
                                                            .Entities
                                                            .FirstOrDefaultAsync(s => s.Id == param.SavingGoalId.Value
                                                                                   && s.UserId == userId
                                                                                   && s.Status == SavingGoalStatus.Active.ToString()
                                                                                   && !s.DeletedTime.HasValue,
                                                                                cancellationToken);
                    if (savingGoalEntity is null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageSavingInValid);
                    }

                    savingGoalEntity.AmountAvailable += param.Amount;
                    await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(savingGoalEntity);
                }

                var expense = _mapper.Map<Transaction>(param);
                expense.UserId = userId.Value;
                expense.TransactionDate = transactionDate.Value;

                var file = param.Invoice;

                if (file != null && file.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);

                    var invoice = new Invoice
                    {
                        ImageByte = ms.ToArray(),
                        Type = param.ImageType!,
                        AESKey = param.AseKey!,
                        SizeNumberKb = (file.Length) / 1024.0,
                        TransactionId = expense.Id
                    };
                    await _unitOfWork.GetRepository<Invoice>().InsertAsync(invoice);
                }

                var balanceAction = cateOfTran.Type.GetFlowDirection() == FlowDirection.Income
                                                                        ? BalanceEnum.Plus
                                                                        : BalanceEnum.Minus;
                var wallet = await _unitOfWork.GetRepository<Wallet>()
                                             .Entities
                                             .FirstOrDefaultAsync(w => w.UserId == userId
                                                                    && !w.DeletedTime.HasValue
                                                                    && w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString(),
                                                                   cancellationToken);
                if (wallet == null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCashWalletNotFound);
                }
                expense.WalletId = wallet.Id;

                await _balanceUtil.AdjustBalanceForWalletAsync(wallet.Id, param.Amount, balanceAction);

                await _unitOfWork.GetRepository<Transaction>().InsertAsync(expense);

                expense.MarkCreated();
                var domainEvents = expense.DomainEvents.ToList();
                expense.ClearDomainEvents();

                await _unitOfWork.SaveAsync();

                _unitOfWork.CommitTransaction();

                _eventPublisher.PublishInBackground(domainEvents);

                return expense.Id;
            }
            catch (BaseException ex)
            {
                _unitOfWork.RollBack();
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "An error occurred while CREATTING expense.");
                throw;
            }
        }
    }
}