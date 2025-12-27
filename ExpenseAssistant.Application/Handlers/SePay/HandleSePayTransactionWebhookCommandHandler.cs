using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Application.Commands.SePay;
using System.Formats.Tar;
using System.Globalization;
using System.Text;

namespace ExpenseAssistant.Application.Handlers.SePay
{
	public class HandleSePayTransactionWebhookCommandHandler : IRequestHandler<HandleSePayTransactionWebhookCommand>
	{
		private readonly ILogger<HandleSePayTransactionWebhookCommandHandler> _logger;
		private readonly IBackgroundTaskQueue _taskQueue;
		private readonly IServiceScopeFactory _scopeFactory;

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
				var _eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();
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

					var user = await _unitOfWork.GetRepository<User>()
										.Entities.FirstOrDefaultAsync(u => u.Id == bank.UserId && !u.DeletedTime.HasValue);

					if (user == null)
					{
						throw new BaseException(StatusCodes.Status404NotFound, "Người dùng không tồn tại.");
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

					//lấy category theo loại giao dịch, nếu "in" và là ví tiết kiệm thì là ReceiveSaving, "in" và ví thường thì ReceiveBank, "out" thì TransferBank

					var defaultQuery = _unitOfWork.GetRepository<DefaultCategory>()
												.Entities
												.Where(c => !c.DeletedTime.HasValue &&
												(c.Type == CategoryType.Expense.ToString()
												|| c.Type == CategoryType.InternalTransferIn.ToString()
                                                || c.Type == CategoryType.InternalTransferOut.ToString()
                                                || c.Type == CategoryType.TransferSaving.ToString()
												|| c.Type == CategoryType.TransferBank.ToString()
												|| c.Type == CategoryType.ReceiveBank.ToString()
												|| c.Type == CategoryType.ReceiveSaving.ToString()
												|| c.Type == CategoryType.Lend.ToString()
												|| c.Type == CategoryType.Repay.ToString()))
												.Select(c => new CategoryInfo
												{
													Id = c.Id,
													Name = c.Name,
													Icon = c.Icon,
													Type = c.Type
												});

					var personalQuery = _unitOfWork.GetRepository<PersonalCategory>()
												.Entities
												.Where(c => !c.DeletedTime.HasValue
												&& c.UserId == bank.UserId
												&& c.Type == CategoryType.Expense.ToString())
												.Select(c => new CategoryInfo
												{
													Id = c.Id,
													Name = c.Name,
													Icon = c.Icon,
													Type = c.Type
												});

					var categoriesResult = await defaultQuery.Concat(personalQuery).ToListAsync(token);

					var normalizedContent = RemoveDiacritics(webhook.Content);
					var category = categoriesResult.FirstOrDefault(c => normalizedContent.Equals(RemoveDiacritics(c.Name)));

					Guid? targetSavingGoalId = null;

					var isSaving = wallet!.WalletType.Code == WalletTypeCodeEnum.SAVINGS.ToString();


					if (category == null && !isSaving)
					{
						
						category = categoriesResult.FirstOrDefault(c => webhook.TransferType == "in" ?
						c.Type == CategoryType.ReceiveBank.ToString()
						: c.Type == CategoryType.TransferBank.ToString());
					}
					else
					{
						if (isSaving)
						{
							var saving = await _unitOfWork.GetRepository<SavingGoal>()
								.Entities
								.FirstOrDefaultAsync(sg => sg.WalletId == wallet.Id && sg.Status == SavingGoalStatus.Active.ToString(), cancellationToken);

							category = categoriesResult.FirstOrDefault(c => webhook.TransferType == "in" ?
										c.Type == CategoryType.ReceiveSaving.ToString()
										: c.Type == CategoryType.TransferSaving.ToString());

							if (saving == null)
							{
								var request = new Transaction
								{
									Amount = webhook.TransferAmount,
									Note = webhook.Content,
									TransactionDate = (DateTimeOffset)ParseTransactionDate(webhook.TransactionDate)!,
									UserId = wallet.UserId,
									WalletId = wallet.Id,
									CategoryId = category!.Id
								};

								var transactionMap = _mapper.Map<Transaction>(request);
								await _unitOfWork.GetRepository<Transaction>().InsertAsync(transactionMap);
								await _unitOfWork.SaveAsync();
								_unitOfWork.CommitTransaction();
								return;
							}

							if (webhook.TransferType == "in")
							{
								saving!.AmountAvailable += webhook.TransferAmount;
								if (saving.AmountAvailable >= saving.TargetAmount)
								{
									saving.Status = SavingGoalStatus.Completed.ToString();
								}
								await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(saving);
							}

							targetSavingGoalId = saving!.Id;
						}

						if (category != null)
                        {
							var isInternalTranfer = category.Type == CategoryType.InternalTransferOut.ToString();

							if (isInternalTranfer)
							{
								category = categoriesResult.FirstOrDefault(c => webhook.TransferType == "in" ?
											c.Type == CategoryType.InternalTransferIn.ToString()
							: c.Type == CategoryType.InternalTransferOut.ToString());
							}
						}
					}

					var transactionRequest = new Transaction
					{
						Amount = webhook.TransferAmount,
						Note = webhook.Content,
						TransactionDate = (DateTimeOffset)ParseTransactionDate(webhook.TransactionDate)!,
						UserId = wallet.UserId,
						WalletId = wallet.Id,
						CategoryId = category!.Id
					};

                    if (targetSavingGoalId != null)
                    {
						transactionRequest.SavingGoalId = targetSavingGoalId;
					}
                    //Luôn tạo transaction
                    var transaction = _mapper.Map<Transaction>(transactionRequest);
					await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

					//nếu là cho vay thì tạo thêm debt
					var isLend = category.Type == CategoryType.Lend.ToString();
					if (isLend)
					{
						var debt = new Debt
						{
							Owner = user.FullName,
							UserId = user.Id,
							Amount = webhook.TransferAmount,
							Type = DebtType.Lend.ToString(),
							Remain = webhook.TransferAmount,
							IsPaid = false,
							TransactionId = transaction.Id
						};

						await _unitOfWork.GetRepository<Debt>().InsertAsync(debt);
					}

					await _unitOfWork.GetRepository<Bank>().UpdateAsync(bank);
					wallet.Balance = webhook.Accumulated;
					await _unitOfWork.GetRepository<Wallet>().UpdateAsync(wallet);

                    transaction.MarkCreated();
                    var domainEvents = transaction.DomainEvents.ToList();
                    transaction.ClearDomainEvents();

                    await _unitOfWork.SaveAsync();

					_unitOfWork.CommitTransaction();

                    _eventPublisher.PublishInBackground(domainEvents);
                }
				catch
				{
					_unitOfWork.RollBack();
					_logger.LogError("CreateSavingGoalTran: An error occurred while creating saving goal transaction for user.");
				}
			});
		}

		private DateTimeOffset? ParseTransactionDate(string? transactionDate)
		{
			if (string.IsNullOrWhiteSpace(transactionDate))
			{
				return DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy"));
			}

			if (DateTimeOffset.TryParse(transactionDate, out var parsedDate))
			{
				return DateTimeHelper.ParseToUtc(parsedDate.ToString("dd/MM/yyyy"));
			}

			return DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy"));
		}

		public static string RemoveDiacritics(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
				return string.Empty;

			// 1. Chuẩn hóa chuỗi sang dạng FormD (tách các dấu ra khỏi ký tự gốc)
			var normalizedString = text.Normalize(NormalizationForm.FormD);
			var stringBuilder = new StringBuilder();

			foreach (var c in normalizedString)
			{
				var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
				// 2. Chỉ giữ lại các ký tự không phải là dấu (NonSpacingMark)
				if (unicodeCategory != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}

			// 3. Trả về dạng FormC và chuyển thành chữ thường để so sánh chính xác
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToLower();
		}
	}
}

