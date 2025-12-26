namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
	public class TextToTranResponse
	{ 
		public string? Advice { get; set; }
		public decimal Total { get; set; }
		public List<DetailResponse> Detail { get; set; }
	}

	public class DetailResponse
	{
		public CategoryRes Category { get; set; }
		public string Date { get; set; }
		public string? Note { get; set; }
		public decimal Price { get; set; }
	}

	public class CategoryRes
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Type { get; set; }
	}
}
