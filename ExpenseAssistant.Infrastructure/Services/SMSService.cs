using ExpenseAssistant.Domain.Stores;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class SMSService : ISMSService
	{
		private readonly SpeedSMSOptions _speedSMSOptions;

		public SMSService(IOptions<SpeedSMSOptions> speedSMSOptions)
		{
			_speedSMSOptions = speedSMSOptions.Value;
		}

		public async Task<bool> SendSMSAsync(string phoneNumber, string message)
		{
			var phone = $"84{phoneNumber.Substring(1)}";
				var requestData = new
				{
					to = new[] { phone },
					content = message,
					sms_type = _speedSMSOptions.Type, 
					brandname = _speedSMSOptions.SenderID
				};

				var json = JsonSerializer.Serialize(requestData);

				NetworkCredential myCreds = new NetworkCredential(_speedSMSOptions.AccessToken, ":x");

				WebClient client = new WebClient();
				client.Credentials = myCreds;
				client.Headers[HttpRequestHeader.ContentType] = "application/json";

				var resposne =  client.UploadString($"{_speedSMSOptions.RootURL}/sms/send", json);
				var result = JsonSerializer.Deserialize<SpeedSMSResponse>(resposne);
				return result.Code == 00;
		}

		public async Task<string> SendTwoFactorCodeAsync(string phoneNumber, string code)
		{
			var message = $"Ma xac thuc cua ban la: {code}. Ma co hieu luc trong 5 phut. Khong chia se ma nay voi bat ky ai.";
			var success = await SendSMSAsync(phoneNumber, message);
			
			return success ? "Mã xác thực đã được gửi đến số điện thoại của bạn" : throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.SEND_OTP_ERROR);
		}

		private class SpeedSMSResponse
		{
			public int Code { get; set; }
			public string Message { get; set; } = string.Empty;
		}
	}
}
