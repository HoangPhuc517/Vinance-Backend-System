using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAssistant.Infrastructure.Services
{
    public class FirebaseService : IFirebaseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FirebaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task SendNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null)
        {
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
            Console.WriteLine("Sent message: " + response);
        }

        public async Task SendNotificationToUserAsync(string userId, string title, string body, Dictionary<string, string>? data = null)
        {
            var tokens = await _unitOfWork.GetRepository<UserDevice>()
                .Entities
                .AsNoTracking()
                .Where(s => s.UserId.ToString() == userId && s.IsActive)
                .Select(s => s.DeviceToken)
                .ToListAsync();

            if (!tokens.Any()) return;

            var message = new MulticastMessage
            {
                Tokens = tokens,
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
                        var invalidToken = tokens[i];
                        await UnregisterTokenAsync(invalidToken);
                    }
                }
            }
        }

        public async Task SendNotificationToAllAsync(string title, string body, Dictionary<string, string>? data = null)
        {
            // FCM giới hạn 500 token mỗi lần gửi
            const int batchSize = 500; 
            var tokens = await _unitOfWork.GetRepository<UserDevice>()
                .Entities
                .AsNoTracking()
                .Where(s => s.IsActive)
                .Select(s => s.DeviceToken)
                .ToListAsync();

            if (!tokens.Any()) return;

            for (int i = 0; i < tokens.Count; i += batchSize)
            {
                var batchTokens = tokens.Skip(i).Take(batchSize).ToList();

                var message = new MulticastMessage
                {
                    Tokens = batchTokens,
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
                            var invalidToken = batchTokens[j];
                            await UnregisterTokenAsync(invalidToken);
                        }
                    }
                }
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
