using ExpenseAssistant.Application.Commands.SePay;
using System.Text.RegularExpressions;

namespace ExpenseAssistant.Application.Handlers.SePay
{
	public class HandleSePayTransactionWebhookCommandHandler : IRequestHandler<HandleSePayTransactionWebhookCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<HandleSePayTransactionWebhookCommandHandler> _logger;
		private readonly IMapper _mapper;
		private readonly IBalanceUtil _balanceUtil;

		public HandleSePayTransactionWebhookCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<HandleSePayTransactionWebhookCommandHandler> logger, IMapper mapper, IBalanceUtil balanceUtil)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _balanceUtil = balanceUtil;
        }

        public async Task<string> Handle(HandleSePayTransactionWebhookCommand request, CancellationToken cancellationToken)
        {
            var webhook = request.WebhookRequest;

            var savingGoalId = ParseSavingGoalIdFromDescription(webhook.Description);

            var savingGoal = await _unitOfWork.GetRepository<SavingGoal>()
                .Entities
                .FirstOrDefaultAsync(sg => sg.Id == savingGoalId.Value, cancellationToken);

            if (savingGoal == null)
            {
                _logger.LogWarning("Saving goal not found: {SavingGoalId}", savingGoalId.Value);
                throw new BaseException(StatusCodes.Status404NotFound, "Mục tiết kiệm không tồn tại.");
            }

            var existingTransaction = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(t => 
                    t.SavingGoalId == savingGoalId.Value &&
                    t.Amount == webhook.TransferAmount &&
                    Math.Abs((t.TransactionDate - ParseTransactionDate(webhook.TransactionDate)).TotalMinutes) < 5,
                    cancellationToken);

            if (existingTransaction != null)
            {
                _logger.LogInformation("Transaction already exists for this webhook. TransactionId: {TransactionId}", existingTransaction.Id);
                return "Giao dịch đã được ghi nhận.";
            }
			var transactionRequest = new CreateSavingTransactionRequest
			{
				Amount = webhook.TransferAmount,
				Note = $"Tiết kiệm qua SePay"
			};
			
			try
			{
				_unitOfWork.BeginTransaction();


				var savingcate = await _unitOfWork.GetRepository<DefaultCategory>()
											.Entities
											.FirstOrDefaultAsync(s => s.Type == CategoryType.TransferSaving.ToString()) ?? throw new BaseException(StatusCodes.Status404NotFound, "Tính năng tiết kiệm không còn khả dụng.");

				var transaction = _mapper.Map<Transaction>(transactionRequest);
				transaction.UserId = savingGoal.UserId;
				transaction.SavingGoalId = savingGoal.Id;
				transaction.CategoryId = savingcate.Id;

                var dateValid = DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy"));

                transaction.TransactionDate = dateValid!.Value;
				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				await _balanceUtil.AdjustBalanceAsync(savingGoal.UserId, transaction.Amount, BalanceEnum.Minus);

				savingGoal.AmountAvailable += transaction.Amount;
				if (savingGoal.AmountAvailable >= savingGoal.TargetAmount)
				{
					savingGoal.Status = SavingGoalStatus.Completed.ToString();
				}
				await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(savingGoal);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return transaction.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				_logger.LogError("CreateSavingGoalTran: An error occurred while creating saving goal transaction for user.");
				throw;
			}

		}

        private Guid? ParseSavingGoalIdFromDescription(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return null;
            }

            var descriptionText = description.Trim();
            
            try
            {
                var parts = descriptionText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                
                if (parts.Length == 0)
                {
                    _logger.LogWarning("Empty description parts. Description: {Description}", descriptionText);
                    return null;
                }
                
                var hexString = parts[parts.Length - 1].Trim();
                
                if (hexString.Length == 32 && Regex.IsMatch(hexString, @"^[0-9A-Fa-f]+$"))
                {
                    var bytes = Convert.FromHexString(hexString);
                    if (bytes.Length == 16)
                    {
                        var guid = new Guid(bytes);
                        _logger.LogInformation("Successfully parsed GUID from description. Hex: {Hex}, GUID: {Guid}", 
                            hexString, guid);
                        return guid;
                    }
                }
                else
                {
                    _logger.LogWarning("Invalid hex string format. Expected 32 hex characters, got: {HexString}. Description: {Description}", 
                        hexString, descriptionText);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse savingGoalId from description. Description: {Description}, Error: {Error}", 
                    descriptionText, ex.Message);
            }

            return null;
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

