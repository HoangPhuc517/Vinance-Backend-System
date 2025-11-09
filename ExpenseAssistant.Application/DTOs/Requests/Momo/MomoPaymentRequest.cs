using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Requests.Momo
{
	public class MomoPaymentRequest
	{
		[JsonPropertyName("partnerCode")]
		public string PartnerCode { get; set; } = string.Empty;

		[JsonPropertyName("partnerName")]
		public string PartnerName { get; set; } = string.Empty;

		[JsonPropertyName("storeId")]
		public string StoreId { get; set; } = string.Empty;

		[JsonPropertyName("requestId")]
		public string RequestId { get; set; } = string.Empty;

		[JsonPropertyName("amount")]
		public long Amount { get; set; }

		[JsonPropertyName("orderId")]
		public string OrderId { get; set; } = string.Empty;

		[JsonPropertyName("orderInfo")]
		public string OrderInfo { get; set; } = string.Empty;

		[JsonPropertyName("redirectUrl")]
		public string RedirectUrl { get; set; } = string.Empty;

		[JsonPropertyName("ipnUrl")]
		public string IpnUrl { get; set; } = string.Empty;

		[JsonPropertyName("requestType")]
		public string RequestType { get; set; } = string.Empty;

		[JsonPropertyName("extraData")]
		public string ExtraData { get; set; } = string.Empty;

		[JsonPropertyName("autoCapture")]
		public bool AutoCapture { get; set; }

		[JsonPropertyName("lang")]
		public string Lang { get; set; } = "vi";

		[JsonPropertyName("signature")]
		public string Signature { get; set; } = string.Empty;

		[JsonPropertyName("items")]
		public List<MomoItem>? Items { get; set; }
	}
}

