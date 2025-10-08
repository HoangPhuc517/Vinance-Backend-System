using ExpenseAssistant.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class GeminiService : IGeminiService
	{
		private readonly HttpClient _httpClient;
		private readonly GeminiOptions _geminiOptions;

		public GeminiService(HttpClient httpClient, IOptions<GeminiOptions> geminiOptions)
		{
			_httpClient = httpClient;
			_geminiOptions = geminiOptions.Value;
		}

		public async Task<string> ClassifyExpensesAsync(string prompt)
		{

			var date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

			var emotion = "hài hước";

			string instruction = @"Bạn là 1 chuyên gia phân tích ngôn ngữ tiếng Việt, hiện tại bạn cần phân tích số tiền các phần mà tôi đã dùng thông qua đoạn text đã được tôi xử lý từ Speech to text. Có 1 số lưu ý sau:
1. ngôn ngữ có thể bị chuyển đổi sai 1 chút
Ví dụ:
Gửi, Rữ, Gử là Rưỡi (50)
Một số keyword có thể là:
Bách Hóa Xanh
Siêu Thị
Xem Phim
Đá Banh
Cà Phê";


			var body = new
			{
				contents = new[]
				{
					new
					{
						role = "user",
						parts = new []
						{
							new { text = instruction + "\n\n" + prompt }
						}
					}
				},
				generationConfig = new
				{
					responseMimeType = "application/json",
					responseSchema = new
					{
						type = "object",
						properties = new
						{
							date = new
							{
								type = "string",
								format = "date-time",
								description = $"Ngày chi tiêu theo định dạng YYYY-MM-DD HH24:MI:SS, nếu người dùng k nói về ngày nào thì hãy trích xuất ngày hiện tại {date}, ví dụ: người dùng nói hôm qua thì date = date - 1 ngày {DateTime.Now.AddDays(-1)}"
							},

							total = new
							{
								type = "number",
								description = "Tổng số tiền chi tiêu tính theo VND, ví dụ: 100000"
							},

							detail = new
							{
								type = "array",
								items = new
								{
									type = "object",
									properties = new
									{
										category = new
										{
											type = "string",
											@enum = new[] { "Ăn uống", "Giải trí", "Chi phí khác", "Tiết kiệm" }
										},
										price = new
										{
											type = "number",
											description = "Số tiền chi tiêu ứng với category tính theo VND, ví dụ: 10000"
										},
										payfor = new
										{
											type = "string",
											description = "Hành động mà người đó chi tiêu ví dụ: Đi chợ, mua đồ, xem phim, đá bóng,.."
										}
									},
									required = new[] { "category", "price", "payfor" }
								}
							},

							advice = new
							{
								type = "string",
								description = $"Cho lời phản hồi dựa trên thái độ mà người dùng muốn, thái độ là {emotion}, ví dụ: thái độ nghiêm khắc thì \"Trời đất ơi, làm gì mà mua hàng shoope tới 1tr lận vậy ....\""
							}
						},
						required = new[] { "detail", "date", "total", "advice" }
					}
				}
			};

			var requestJson = JsonSerializer.Serialize(body);

			var url = $"{_geminiOptions.BaseAddress}/{_geminiOptions.ModelId}:{_geminiOptions.Endpoint}?key={_geminiOptions.ApiKey}";

			var response = await _httpClient.PostAsync(url, new StringContent(requestJson, Encoding.UTF8, "application/json"));
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, $"Gemini API Error: {response.StatusCode}\n{json}");
			}

			var root = JsonNode.Parse(json);
			string combinedText = string.Empty;
			var candidatesNode = root?["candidates"] as JsonArray;
			if (candidatesNode != null && candidatesNode.Count > 0)
			{
				var first = candidatesNode[0];
				var candidateContent = first?["content"];
				var parts = candidateContent?["parts"] as JsonArray;
				if (parts != null)
				{
					var sbParts = new StringBuilder();
					foreach (var p in parts)
					{
						var t = p?["text"]?.ToString();
						if (!string.IsNullOrEmpty(t)) sbParts.Append(t);
					}
					combinedText = sbParts.ToString();
				}
			}

			return combinedText;
		}
	}
}
