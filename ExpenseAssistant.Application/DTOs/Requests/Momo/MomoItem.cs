using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Requests.Momo
{
	public class MomoItem
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;

		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;

		[JsonPropertyName("price")]
		public long Price { get; set; }

		[JsonPropertyName("currency")]
		public string Currency { get; set; } = "VND";

		[JsonPropertyName("quantity")]
		public int Quantity { get; set; }

		[JsonPropertyName("totalPrice")]
		public long TotalPrice { get; set; }
	}
}

