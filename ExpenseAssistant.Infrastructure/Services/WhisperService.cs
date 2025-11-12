using System.Net.Http.Headers;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class WhisperService : IWhisperService
	{
		private readonly WhisperOptions _options;

		public WhisperService(IOptions<WhisperOptions> options)
		{
			_options = options.Value;
		}

		public async Task<string> TranscribeAsync(IFormFile audio)
		{
			using var httpClient = new HttpClient();
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.Secret);

			using var stream = audio.OpenReadStream();
			var content = new StreamContent(stream);
			content.Headers.ContentType = new MediaTypeHeaderValue(audio.ContentType);

			var response = await httpClient.PostAsync(_options.ModelPath, content);
			var responseText = await response.Content.ReadAsStringAsync();

			string text = responseText;
			try
			{
				var trimmed = responseText.Trim();

				// Trường hợp 1: Response là JSON string đã được escape (bắt đầu bằng ")
				if (trimmed.StartsWith("\"") && trimmed.EndsWith("\""))
				{
					// Deserialize JSON string để lấy JSON object bên trong
					var deserialized = JsonSerializer.Deserialize<string>(trimmed);
					if (deserialized != null)
					{
						trimmed = deserialized;
					}
				}

				// Trường hợp 2: Response là JSON object (bắt đầu bằng {)
				if (trimmed.StartsWith("{") && trimmed.EndsWith("}"))
				{
					using var doc = JsonDocument.Parse(trimmed);
					var root = doc.RootElement;
					if (root.TryGetProperty("text", out var textElement))
					{
						text = textElement.GetString() ?? responseText;
					}
				}
			}
			catch
			{
				text = responseText;
			}

			return text;
		}

	}
}
