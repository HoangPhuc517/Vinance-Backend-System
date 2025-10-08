namespace ExpenseAssistant.Application.DTOs.Requests
{
	public class UserRequest
	{
		public string FacebookId { get; set; } = default!;
		public string Email { get; set; } = default!;
		public string FullName { get; set; } = default!;
		public string PictureUrl { get; set; } = default!;
	}
}
