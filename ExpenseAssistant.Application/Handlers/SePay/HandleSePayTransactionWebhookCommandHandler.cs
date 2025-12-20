using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Application.Commands.SePay;

namespace ExpenseAssistant.Application.Handlers.SePay
{
	public class HandleSePayTransactionWebhookCommandHandler : IRequestHandler<HandleSePayTransactionWebhookCommand>
	{
		private readonly ILogger<HandleSePayTransactionWebhookCommandHandler> _logger;
		private readonly IBackgroundTaskQueue _taskQueue;
		private readonly IServiceScopeFactory	_scopeFactory;

		public HandleSePayTransactionWebhookCommandHandler(ILogger<HandleSePayTransactionWebhookCommandHandler> logger, IMapper mapper, IBackgroundTaskQueue taskQueue, IServiceScopeFactory scopeFactory)
		{
			_logger = logger;
			_taskQueue = taskQueue;
			_scopeFactory = scopeFactory;
		}

		public async Task Handle(HandleSePayTransactionWebhookCommand request, CancellationToken cancellationToken)
		{
			_taskQueue.QueueBackgroundWorkItem(async token =>
			{
				using var scope = _scopeFactory.CreateScope();
				var _mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
				var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
				try
				{
					_unitOfWork.BeginTransaction();

					var webhook = request.WebhookRequest;

					//lấy bank theo số tài khoản và bank chưa bị xóa
					var bank = await _unitOfWork.GetRepository<Bank>()
						.Entities
						.FirstOrDefaultAsync(b => b.BankNumber == webhook.AccountNumber && !b.DeletedTime.HasValue, cancellationToken);

					if (bank == null)
					{
						throw new BaseException(StatusCodes.Status404NotFound, "Ngân hàng không tồn tại trong hệ thống.");
					}

					//lấy ví theo số tài khoản ngân hàng và ví chưa bị xóa, có cả thông tin bank và wallettype
					var wallet = await _unitOfWork.GetRepository<Wallet>()
					   .FirstOrDefaultWithIncludesAsync(
						predicate: w => w.BankId == bank.Id && !w.DeletedTime.HasValue,
						includes: _ => _.Include(w => w.Bank)
										.Include(w => w.WalletType));

					//cập nhật accumulated cho bank
					bank.Accumulated = webhook.Accumulated;
					//check nếu k có wallet thì chỉ cập nhật accumulated cho bank và dừng
					if (wallet == null)
					{
						await _unitOfWork.GetRepository<Bank>().UpdateAsync(bank);
						await _unitOfWork.SaveAsync();
						_unitOfWork.CommitTransaction();
						return;
					}

					var isSaving = wallet!.WalletType.Code == WalletTypeCodeEnum.SAVINGS.ToString();

					//lấy category theo loại giao dịch, nếu "in" và là ví tiết kiệm thì là ReceiveSaving, "in" và ví thường thì ReceiveBank, "out" thì TransferBank
					var category = await _unitOfWork.GetRepository<DefaultCategory>()
						.Entities
						.FirstOrDefaultAsync(c =>
						(webhook.TransferType == "in" ?
						(isSaving ?
						c.Type == CategoryType.ReceiveSaving.ToString() :
						c.Type == CategoryType.ReceiveBank.ToString()) :
						c.Type == CategoryType.TransferBank.ToString())
						, cancellationToken);

					var transactionRequest = new Transaction
					{
						Amount = webhook.TransferAmount,
						Note = webhook.Content,
						TransactionDate = ParseTransactionDate(webhook.TransactionDate),
						UserId = wallet.UserId,
						WalletId = wallet.Id,
						CategoryId = category!.Id
					};

					if (isSaving)
					{
						var saving = await _unitOfWork.GetRepository<SavingGoal>()
							.Entities
							.FirstOrDefaultAsync(sg => sg.WalletId == wallet.Id, cancellationToken);

						if (webhook.TransferType == "in")
						{
							saving.AmountAvailable += webhook.TransferAmount;
							if (saving.AmountAvailable >= saving.TargetAmount)
							{
								saving.Status = SavingGoalStatus.Completed.ToString();
							}
							transactionRequest.SavingGoalId = saving.Id;
							await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(saving);
						}
					}

					var transaction = _mapper.Map<Transaction>(transactionRequest);

					await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

					await _unitOfWork.GetRepository<Bank>().UpdateAsync(bank);
					wallet.Balance = webhook.Accumulated;
					await _unitOfWork.GetRepository<Wallet>().UpdateAsync(wallet);

					await _unitOfWork.SaveAsync();

					_unitOfWork.CommitTransaction();
				}
				catch
				{
					_unitOfWork.RollBack();
					_logger.LogError("CreateSavingGoalTran: An error occurred while creating saving goal transaction for user.");
					throw;
				}
			});
		}

		private DateTimeOffset ParseTransactionDate(string? transactionDate)
		{
			if (string.IsNullOrWhiteSpace(transactionDate))
			{
				return DateTimeOffset.UtcNow;
			}

			if (DateTimeOffset.TryParse(transactionDate, out var parsedDate))
			{
				return parsedDate.ToUniversalTime();
			}

			return DateTimeOffset.UtcNow;
		}
	}
}

