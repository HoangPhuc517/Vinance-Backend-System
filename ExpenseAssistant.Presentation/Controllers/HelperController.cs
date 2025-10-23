using ExpenseAssistant.Application.DTOs.Requests.Helper;
using ExpenseAssistant.Application.Services;

namespace ExpenseAssistant.Presentation.Controllers
{
    [ApiController]
	[Route("api/helper")]
	public class HelperController : ControllerBase
	{
		private readonly IWebHostEnvironment _env;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly GeminiOptions _geminiOptions;
		private readonly IRsaService _rsaService;

		public HelperController(
			IWebHostEnvironment env,
			IHttpClientFactory httpClientFactory,
			IOptions<GeminiOptions> geminiOptions,
			IRsaService rsaService)
		{
			_env = env;
			_httpClientFactory = httpClientFactory;
			_geminiOptions = geminiOptions.Value;
            _rsaService = rsaService;
		}

		[HttpGet("flows")]
		[AllowAnonymous]
		[Produces("application/json")]
		public IActionResult GetFlows()
		{
			var webRoot = _env.WebRootPath ?? "wwwroot";
			var dir = Path.Combine(webRoot, "swagger", "flows");
			var file = Path.Combine(dir, "flows.json");
			if (!System.IO.File.Exists(file))
			{
				return Ok(new { groups = Array.Empty<object>() });
			}
			try
			{
				var json = System.IO.File.ReadAllText(file);
				var doc = JsonSerializer.Deserialize<FlowsStore>(json);
				if (doc == null)
				{
					return Ok(new { groups = Array.Empty<object>() });
				}
				return Ok(doc);
			}
			catch
			{
				return Ok(new { groups = Array.Empty<object>() });
			}
		}

		[HttpPost("flows/save")]
		public async Task<IActionResult> SaveFlows([FromBody] FlowsStore payload)
		{
			if (payload == null)
			{
				return BadRequest(new { message = "Invalid payload" });
			}

			var webRoot = _env.WebRootPath ?? "wwwroot";
			var dir = Path.Combine(webRoot, "swagger", "flows");
			Directory.CreateDirectory(dir);
			var file = Path.Combine(dir, "flows.json");

			var options = new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
			};
			var json = JsonSerializer.Serialize(payload, options);
			await System.IO.File.WriteAllTextAsync(file, json);

			return Ok(new { success = true });
		}

		[HttpPost("ai/generate-body")]
		public async Task<IActionResult> GenerateBody([FromBody] GenerateBodyRequest request)
		{
			var apiKey = _geminiOptions.ApiKey;
			if (string.IsNullOrWhiteSpace(apiKey))
			{
				return BadRequest(new { message = "Missing Gemini:ApiKey configuration" });
			}

			var client = _httpClientFactory.CreateClient();
			client.DefaultRequestHeaders.Accept.Clear();
			client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

			var endpoint =
				$"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={Uri.EscapeDataString(apiKey)}";

			var systemPrompt = @"
Bạn là trợ lý testing API. 
Nhiệm vụ: Sinh ra JSON request body **CHÍNH XÁC** theo schema cho trước.
- Phải dùng ĐÚNG các field có trong schema, không thêm field ngoài.
- Phải giữ nguyên kiểu dữ liệu (string, number, object, array).
- Sinh dữ liệu mẫu thực tế (ưu tiên tiếng Việt).
- Output chỉ là JSON, không markdown, không ```json.
";

			var userContent = new
			{
				instructions = "Hãy sinh dữ liệu JSON phù hợp với schema bên dưới.",
				schema = request.Schema
			};

			var payload = new
			{
				contents = new[]
				{
					new
					{
						parts = new object[]
						{
							new { text = systemPrompt },
							new { text = JsonSerializer.Serialize(userContent) }
						}
					}
				}
			};

			var json = JsonSerializer.Serialize(payload);
			var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
			{
				Content = new StringContent(json, Encoding.UTF8, "application/json")
			};

			var response = await client.SendAsync(httpRequest);
			var body = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				return StatusCode((int)response.StatusCode, new { message = "Gemini error", details = body });
			}

			try
			{
				using var doc = JsonDocument.Parse(body);
				var root = doc.RootElement;
				var text = root
					.GetProperty("candidates")[0]
					.GetProperty("content")
					.GetProperty("parts")[0]
					.GetProperty("text")
					.GetString();

				if (string.IsNullOrWhiteSpace(text))
				{
					return Ok(new { message = "No content generated" });
				}

				string trimmed = text.Trim();
				if (trimmed.StartsWith("```") )
				{
					int start = trimmed.IndexOf('{');
					int end = trimmed.LastIndexOf('}');
					if (start >= 0 && end >= start)
					{
						trimmed = trimmed.Substring(start, end - start + 1);
					}
				}

				object? parsed = null;
				try
				{
					parsed = JsonSerializer.Deserialize<object>(trimmed);
				}
				catch { }

				return Ok(parsed);
			}
			catch
			{
				return Ok(body);
			}
		}

		public class FlowsStore
		{
			public List<FlowGroup> Groups { get; set; } = new();
		}

		public class FlowGroup
		{
			public string? Name { get; set; }
			public List<FlowStep> Steps { get; set; } = new();
		}

		public class FlowStep
		{
			public string? Label { get; set; }
			public string? Url { get; set; }
			public string? Note { get; set; }
		}


		[HttpPost("rsa/test")]
		public async Task<IActionResult> TestRsa([FromBody] string request)
		{
            if (string.IsNullOrWhiteSpace(request))
                return BadRequest("Request is empty.");

            try
            {
                // Mã hóa
                var encrypted = _rsaService.Encrypt(request);

                // Giải mã
                var decrypted = _rsaService.Decrypt(encrypted);

                // Trả về kết quả
                return Ok(new
                {
                    Original = request,
                    Encrypted = encrypted,
                    Decrypted = decrypted
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "RSA test failed.",
                    Error = ex.Message
                });
            }
        }
	}
}
