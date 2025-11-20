using System;

namespace ExpenseAssistant.Application.DTOs.Responses.SavingGoals
{
	public class SavingTypeResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Icon { get; set; }
        public string Status { get; set; } 
        public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
	}
}

