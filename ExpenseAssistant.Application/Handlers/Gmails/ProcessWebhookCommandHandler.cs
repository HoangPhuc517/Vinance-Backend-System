using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Application.Commands.Gmails;
using ExpenseAssistant.Application.DTOs.Requests.Gmail;
using System.Text.Json;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class ProcessWebhookCommandHandler : IRequestHandler<ProcessWebhookCommand>
	{
		private readonly IBackgroundTaskQueue _taskQueue;
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<ProcessWebhookCommandHandler> _logger;

		public ProcessWebhookCommandHandler(
			IBackgroundTaskQueue taskQueue, 
			IServiceScopeFactory scopeFactory,
			ILogger<ProcessWebhookCommandHandler> logger)
		{
			_taskQueue = taskQueue;
			_scopeFactory = scopeFactory;
			_logger = logger;
		}

		public Task Handle(ProcessWebhookCommand request, CancellationToken cancellationToken)
		{
			_taskQueue.QueueBackgroundWorkItem(async token =>
			{
				try
				{
					using var scope = _scopeFactory.CreateScope();
					var gmailService = scope.ServiceProvider.GetRequiredService<IGmailScannerService>();
					var gemini = scope.ServiceProvider.GetRequiredService<IGeminiService>();
					var heuristic = scope.ServiceProvider.GetRequiredService<ITransactionHeuristicUtil>();
					var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
					
					var payloadObj = JsonSerializer.Deserialize<WebhookPayload>(request.Payload, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});

					if (payloadObj == null || string.IsNullOrEmpty(payloadObj.EmailAddress) || payloadObj.HistoryId == 0)
					{
						_logger.LogWarning("Invalid webhook payload: {Payload}", request.Payload);
						return;
					}

					var gmail = await uow.GetRepository<Gmail>().Entities
						.FirstOrDefaultAsync(g => g.Address == payloadObj.EmailAddress && g.IsActive, token);

					if (gmail == null)
					{
						_logger.LogWarning("Gmail not found or inactive for email: {EmailAddress}", payloadObj.EmailAddress);
						return;
					}

					var categoriesResult = new List<CategoryDefine>();
					var defaultCategories = await uow.GetRepository<DefaultCategory>()
						.Entities
						.Where(c => !c.ParentId.HasValue)
						.ToListAsync(token);

					var personalCategories = await uow.GetRepository<PersonalCategory>()
						.Entities
						.Where(c => !c.ParentId.HasValue && c.UserId == gmail.UserId)
						.ToListAsync(token);

					categoriesResult.AddRange(defaultCategories.Select(c => new CategoryDefine { Id = c.Id, Name = c.Name }));
					categoriesResult.AddRange(personalCategories.Select(c => new CategoryDefine { Id = c.Id, Name = c.Name }));

						var startHistoryId = string.IsNullOrWhiteSpace(gmail.LastHistoryId)
							? payloadObj.HistoryId.ToString()
							: gmail.LastHistoryId;

						var historyResult = await gmailService.GetMessageIdsFromHistoryAsync(
							gmail.Id,
							startHistoryId);

					var messageIds = historyResult.MessageIds;

					if (messageIds == null || messageIds.Count == 0)
					{
						_logger.LogInformation("No new messages found in history {HistoryId} for {EmailAddress}", 
							payloadObj.HistoryId, payloadObj.EmailAddress);
						gmail.LastHistoryId = historyResult.LatestHistoryId;
						await uow.GetRepository<Gmail>().UpdateAsync(gmail);
						await uow.SaveAsync();
						return;
					}

					var savedCount = 0;

					foreach (var messageId in messageIds)
					{
						try
						{
							var messageDetail = await gmailService.GetMessageDetailAsync(gmail.AccessToken, messageId);

							var (subject, from, bodyText, attachments) = gmailService.ParseMessageContent(messageDetail);

							var existingMessage = await uow.GetRepository<GmailMessage>()
								.Entities
								.FirstOrDefaultAsync(m =>
									m.GmailId == gmail.Id &&
									m.messageId == messageId,
									token);

							if (existingMessage != null)
							{
								continue;
							}

							if (!heuristic.LooksLikeTransaction(subject, messageDetail.Snippet, bodyText))
							{
								continue;
							}

							var classification = await gemini.ClassifyInvoiceAsync(subject, messageDetail.Snippet, bodyText, categoriesResult);

							if (classification.IsInvoice && classification.Confidence > 0.5)
							{
								var transactionDate = DateTimeOffset.UtcNow;
								if (!string.IsNullOrEmpty(classification.TransactionDate) &&
									DateTimeOffset.TryParse(classification.TransactionDate, out var aiDate))
								{
									transactionDate = aiDate;
								}
								else if (!string.IsNullOrEmpty(messageDetail.InternalDate) && long.TryParse(messageDetail.InternalDate, out var ts))
								{
									transactionDate = DateTimeOffset.FromUnixTimeMilliseconds(ts);
								}

								// Luôn lưu ở UTC để phù hợp PostgreSQL timestamp with time zone
								transactionDate = transactionDate.ToUniversalTime();

								Guid? categoryId = null;
								if (!string.IsNullOrEmpty(classification.CategoryId) && Guid.TryParse(classification.CategoryId, out var cid))
								{
									if (categoriesResult.Any(c => c.Id == cid))
									{
										categoryId = cid;
									}
								}

								var gmailMessage = new GmailMessage
								{
									messageId = messageId,
									Subject = subject,
									From = from,
									Snippet = messageDetail.Snippet,
									TransactionDate = transactionDate,
									Amount = classification.Amount,
									Note = classification.Note,
									CategoryId = categoryId,
									GmailId = gmail.Id
								};

								await uow.GetRepository<GmailMessage>().InsertAsync(gmailMessage);
								savedCount++;
							}
						}
						catch (Exception ex)
						{
							_logger.LogWarning(ex, "Error processing message {MessageId} from webhook", messageId);
						}
					}

					gmail.LastHistoryId = historyResult.LatestHistoryId;
					await uow.GetRepository<Gmail>().UpdateAsync(gmail);
					await uow.SaveAsync();
					_logger.LogInformation("Webhook processed for {EmailAddress}. Saved {Count} invoice messages. LastHistoryId updated to {HistoryId}", 
						payloadObj.EmailAddress, savedCount, gmail.LastHistoryId);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error processing Gmail webhook: {Payload}", request.Payload);
				}
			});

			return Task.CompletedTask;
		}
	}
}
