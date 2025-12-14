using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class InvoiceClassificationResponse
	{
		[JsonPropertyName("isInvoice")]
		public bool IsInvoice { get; set; }

		[JsonPropertyName("confidence")]
		public double Confidence { get; set; }

		[JsonPropertyName("reason")]
		public string? Reason { get; set; }

		[JsonPropertyName("amount")]
		public decimal? Amount { get; set; }

		[JsonPropertyName("note")]
		public string? Note { get; set; }

		[JsonPropertyName("categoryId")]
		public string? CategoryId { get; set; }

		[JsonPropertyName("transactionDate")]
		public string? TransactionDate { get; set; }
	}
}

