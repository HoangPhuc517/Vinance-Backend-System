using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.DTOs.Requests.AI
{
	public class AudioUploadRequest
	{
		[Required]
		public IFormFile AudioFile { get; set; } = null!;
	}
}
