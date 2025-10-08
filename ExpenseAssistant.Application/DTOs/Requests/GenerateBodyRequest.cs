namespace ExpenseAssistant.Application.DTOs.Requests
{
	public class GenerateBodyRequest
	{
		public string? Path { get; set; }
		public string? Method { get; set; }
		public object? Schema { get; set; }
		public string? Instructions { get; set; }
	}
}
