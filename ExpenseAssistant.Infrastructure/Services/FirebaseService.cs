
namespace ExpenseAssistant.Infrastructure.Services
{
	public class FirebaseService : IFirebaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;
        private readonly ILogger<FirebaseService> _logger;

        public FirebaseService(IUnitOfWork unitOfWork, HttpClient httpClient, ILogger<FirebaseService> logger)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
            _logger = logger;
        }

        private bool IsExpoPushToken(string token)
        {
            return !string.IsNullOrEmpty(token) && token.StartsWith("ExponentPushToken[", StringComparison.OrdinalIgnoreCase);
        }

        private async Task SendExpoPushNotificationAsync(string expoPushToken, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                var expoPushUrl = "https://exp.host/--/api/v2/push/send";
                
                var payload = new
                {
                    to = expoPushToken,
                    title = title,
                    body = body,
                    data = data ?? new Dictionary<string, string>(),
                    sound = "default",
                    priority = "high"
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(expoPushUrl, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Expo push notification sent successfully. Response: {Response}", responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Expo push notification to {Token}", expoPushToken);
                throw;
            }
        }

        public async Task SendNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                if (IsExpoPushToken(deviceToken))
                {
                    await SendExpoPushNotificationAsync(deviceToken, title, body, data);
                    return;
                }

                if (FirebaseMessaging.DefaultInstance == null)
                {
                    throw new InvalidOperationException("Firebase is not initialized. Please configure Firebase in Program.cs");
                }

                var message = new Message()
                {
                    Token = deviceToken,
                    Notification = new Notification
                    {
                        Title = title,
                        Body = body
                    },
                    Data = data ?? new Dictionary<string, string>()
                };

                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("FCM notification sent successfully. Response: {Response}", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to {Token}: {GmailMessage}", deviceToken, ex.Message);
                throw;
            }
        }

        public async Task SendNotificationToUserAsync(string userId, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                var tokens = await _unitOfWork.GetRepository<UserDevice>()
                    .Entities
                    .AsNoTracking()
                    .Where(s => s.UserId.ToString() == userId && s.IsActive)
                    .Select(s => s.DeviceToken)
                    .ToListAsync();

                if (!tokens.Any()) return;

                // Separate Expo tokens and FCM tokens
                var expoTokens = tokens.Where(IsExpoPushToken).ToList();
                var fcmTokens = tokens.Where(t => !IsExpoPushToken(t)).ToList();

                // Send to Expo tokens
                foreach (var expoToken in expoTokens)
                {
                    try
                    {
                        await SendExpoPushNotificationAsync(expoToken, title, body, data);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send Expo notification to {Token}, marking as inactive", expoToken);
                        await UnregisterTokenAsync(expoToken);
                    }
                }

                // Send to FCM tokens
                if (fcmTokens.Any())
                {
                    if (FirebaseMessaging.DefaultInstance == null)
                    {
                        throw new InvalidOperationException("Firebase is not initialized. Please configure Firebase in Program.cs");
                    }

                    var message = new MulticastMessage
                    {
                        Tokens = fcmTokens,
                        Notification = new Notification
                        {
                            Title = title,
                            Body = body
                        },
                        Data = data ?? new Dictionary<string, string>()
                    };

                    var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                    // Xử lý token không hợp lệ
                    for (int i = 0; i < response.Responses.Count; i++)
                    {
                        if (!response.Responses[i].IsSuccess)
                        {
                            var error = response.Responses[i].Exception;
                            if (error.MessagingErrorCode == MessagingErrorCode.Unregistered)
                            {
                                var invalidToken = fcmTokens[i];
                                await UnregisterTokenAsync(invalidToken);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to user {UserId}: {GmailMessage}", userId, ex.Message);
                throw;
            }
        }

        public async Task SendNotificationToAllAsync(string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                var tokens = await _unitOfWork.GetRepository<UserDevice>()
                    .Entities
                    .AsNoTracking()
                    .Where(s => s.IsActive)
                    .Select(s => s.DeviceToken)
                    .ToListAsync();

                if (!tokens.Any()) return;

                // Separate Expo tokens and FCM tokens
                var expoTokens = tokens.Where(IsExpoPushToken).ToList();
                var fcmTokens = tokens.Where(t => !IsExpoPushToken(t)).ToList();

                // Send to Expo tokens (Expo supports up to 100 tokens per request)
                const int expoBatchSize = 100;
                for (int i = 0; i < expoTokens.Count; i += expoBatchSize)
                {
                    var batchExpoTokens = expoTokens.Skip(i).Take(expoBatchSize).ToList();
                    try
                    {
                        var expoPushUrl = "https://exp.host/--/api/v2/push/send";
                        var messages = batchExpoTokens.Select(token => new
                        {
                            to = token,
                            title = title,
                            body = body,
                            data = data ?? new Dictionary<string, string>(),
                            sound = "default",
                            priority = "high"
                        }).ToArray();

                        var json = JsonSerializer.Serialize(messages);
                        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                        var response = await _httpClient.PostAsync(expoPushUrl, content);
                        response.EnsureSuccessStatusCode();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending batch Expo notifications");
                    }
                }

                // Send to FCM tokens (FCM giới hạn 500 token mỗi lần gửi)
                if (fcmTokens.Any())
                {
                    if (FirebaseMessaging.DefaultInstance == null)
                    {
                        throw new InvalidOperationException("Firebase is not initialized. Please configure Firebase in Program.cs");
                    }

                    const int fcmBatchSize = 500;
                    for (int i = 0; i < fcmTokens.Count; i += fcmBatchSize)
                    {
                        var batchFcmTokens = fcmTokens.Skip(i).Take(fcmBatchSize).ToList();

                        var message = new MulticastMessage
                        {
                            Tokens = batchFcmTokens,
                            Notification = new Notification
                            {
                                Title = title,
                                Body = body
                            },
                            Data = data ?? new Dictionary<string, string>()
                        };

                        var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                        for (int j = 0; j < response.Responses.Count; j++)
                        {
                            if (!response.Responses[j].IsSuccess)
                            {
                                var error = response.Responses[j].Exception;
                                if (error.MessagingErrorCode == MessagingErrorCode.Unregistered)
                                {
                                    var invalidToken = batchFcmTokens[j];
                                    await UnregisterTokenAsync(invalidToken);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to all users: {GmailMessage}", ex.Message);
                throw;
            }
        }

        private async Task UnregisterTokenAsync(string token)
        {
            var tokenEntity = await _unitOfWork.GetRepository<UserDevice>()
                .Entities
                .FirstOrDefaultAsync(x => x.DeviceToken == token);

            if (tokenEntity != null)
            {
                tokenEntity.IsActive = false;
                await _unitOfWork.SaveAsync();
            }
        }

    }
}
