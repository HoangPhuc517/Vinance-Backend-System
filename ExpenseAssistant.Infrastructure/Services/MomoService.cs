using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Responses.Momo;
using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class MomoService : IMomoService
	{
		private readonly HttpClient _httpClient;
		private readonly MomoOptions _momoOptions;
		private readonly ILogger<MomoService> _logger;

		public MomoService(HttpClient httpClient, IOptions<MomoOptions> momoOptions, ILogger<MomoService> logger)
		{
			_httpClient = httpClient;
			_momoOptions = momoOptions.Value;
			_logger = logger;
		}

		public async Task<CreateMomoPaymentLinkResponse> CreatePaymentLink(string orderId, long amount, string orderInfo, string requestId, List<MomoItem> items)
		{
			_logger.LogInformation("=== CREATING MOMO PAYMENT LINK ===");
			_logger.LogInformation("OrderId: {OrderId}, Amount: {Amount}", orderId, amount);
			_logger.LogInformation("IpnUrl (Webhook): {IpnUrl}", _momoOptions.IpnUrl);
			_logger.LogInformation("RedirectUrl: {RedirectUrl}", _momoOptions.RedirectUrl);

            var extraData = string.Empty;
			var rawHash = $"accessKey={_momoOptions.AccessKey}&amount={amount}&extraData={extraData}&ipnUrl={_momoOptions.IpnUrl}&orderId={orderId}&orderInfo={orderInfo}&partnerCode={_momoOptions.PartnerCode}&redirectUrl={_momoOptions.RedirectUrl}&requestId={requestId}&requestType={_momoOptions.RequestType}";
			
			var signature = ComputeHmacSha256(rawHash, _momoOptions.SecretKey);
			
			var paymentRequest = new MomoPaymentRequest
			{
				PartnerCode = _momoOptions.PartnerCode,
				PartnerName = "ViNance",
				StoreId = _momoOptions.PartnerCode,
				RequestId = requestId,
				Amount = amount,
				OrderId = orderId,
				OrderInfo = orderInfo,
				RedirectUrl = _momoOptions.RedirectUrl,
				IpnUrl = _momoOptions.IpnUrl,
				RequestType = _momoOptions.RequestType,
				ExtraData = extraData,
				AutoCapture = _momoOptions.AutoCapture,
				Lang = _momoOptions.Lang,
				Signature = signature,
				Items = items
			};

			var jsonContent = JsonSerializer.Serialize(paymentRequest, new JsonSerializerOptions
			{
				DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
				WriteIndented = false
			});
			
			var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

			try
			{
				var response = await _httpClient.PostAsync(_momoOptions.BaseUrl, content);
				var responseContent = await response.Content.ReadAsStringAsync();

				MomoPaymentResponse? paymentResponse = null;
				try
				{
					paymentResponse = JsonSerializer.Deserialize<MomoPaymentResponse>(responseContent, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});
				}
				catch (JsonException ex)
				{
					_logger.LogWarning(ex, "Failed to deserialize MoMo response as JSON: {Content}", responseContent);
					throw;
				}

				if (!response.IsSuccessStatusCode)
				{
					var errorMessage = paymentResponse?.Message ?? responseContent;
					throw new BaseException(StatusCodes.Status500InternalServerError, $"Lỗi kết nối với MoMo ({response.StatusCode}): {errorMessage}");
				}

				if (paymentResponse == null)
				{
					throw new BaseException(StatusCodes.Status500InternalServerError, "Không thể xử lý phản hồi từ MoMo. Vui lòng thử lại sau.");
				}

				if (paymentResponse.ResultCode != 0)
				{
					var momoMessage = paymentResponse.Message ?? "Không xác định";
					throw new BaseException(StatusCodes.Status400BadRequest, $"Tạo link thanh toán MoMo thất bại: {momoMessage} (Mã lỗi: {paymentResponse.ResultCode})");
				}

				var paymentUrl = paymentResponse.PayUrl ?? paymentResponse.ShortLink ?? paymentResponse.Deeplink ?? string.Empty;
				
				if (string.IsNullOrEmpty(paymentUrl))
				{
					throw new BaseException(StatusCodes.Status500InternalServerError, "MoMo không trả về link thanh toán. Vui lòng thử lại sau.");
				}

				return new CreateMomoPaymentLinkResponse
				{
					PaymentUrl = paymentUrl,
					OrderId = orderId,
					RequestId = requestId
				};
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex, "HTTP error creating MoMo payment link for OrderId: {OrderId}", orderId);
				throw;
			}
			catch
			{
				_logger.LogError("Error creating MoMo payment link for OrderId: {OrderId}", orderId);
				throw;
			}
		}

		public Task<VerifiedMomoIpnData> VerifyIpnCallback(MomoIpnRequest ipnRequest)
		{
			if (ipnRequest == null)
			{
				throw new ArgumentNullException(nameof(ipnRequest));
			}
			
			var extraData = ipnRequest.ExtraData ?? string.Empty;
			var message = ipnRequest.Message ?? string.Empty;
			var orderInfo = ipnRequest.OrderInfo ?? string.Empty;
			var orderType = ipnRequest.OrderType ?? string.Empty;
			var payType = ipnRequest.PayType ?? string.Empty;
			
			var rawHashWithEncoding = $"accessKey={_momoOptions.AccessKey}&amount={ipnRequest.Amount}&extraData={extraData}&message={message}&orderId={ipnRequest.OrderId}&orderInfo={orderInfo}&orderType={orderType}&partnerCode={ipnRequest.PartnerCode}&payType={payType}&requestId={ipnRequest.RequestId}&responseTime={ipnRequest.ResponseTime}&resultCode={ipnRequest.ResultCode}&transId={ipnRequest.TransId}";
			var expectedSignature = ComputeHmacSha256(rawHashWithEncoding, _momoOptions.SecretKey);
		
		
			if (ipnRequest.Signature != expectedSignature)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Chữ ký xác thực từ MoMo không hợp lệ. Vui lòng kiểm tra lại.");
			}
			
			var verifiedData = new VerifiedMomoIpnData
			{
				OrderId = ipnRequest.OrderId ?? string.Empty,
				Amount = ipnRequest.Amount ?? 0,
				ResultCode = ipnRequest.ResultCode ?? -1,
				Message = ipnRequest.Message ?? string.Empty,
				TransId = ipnRequest.TransId
			};

			return Task.FromResult(verifiedData);
		}

		private string ComputeHmacSha256(string data, string key)
		{
			var keyBytes = Encoding.UTF8.GetBytes(key);
			var dataBytes = Encoding.UTF8.GetBytes(data);

			using var hmac = new HMACSHA256(keyBytes);
			var hashBytes = hmac.ComputeHash(dataBytes);
			return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
		}
	}
}

