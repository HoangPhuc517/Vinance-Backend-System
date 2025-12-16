using ExpenseAssistant.Application.DTOs.Requests.Expense;
using ExpenseAssistant.Application.DTOs.Responses.Gmail;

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

		public async Task<string> ClassifyExpensesAsync(string prompt, string emotion, List<CategoryDefine> categories)
		{

			var date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

			// Tạo mapping category name -> ID để gửi trong instruction
			var categoryMapping = string.Join("\n", categories.Select(c => $"- {c.Name} (ID: {c.Id})"));

			string instruction = $@"Bạn là 1 chuyên gia phân tích ngôn ngữ tiếng Việt, hiện tại bạn cần phân tích số tiền các phần mà tôi đã dùng thông qua đoạn text đã được tôi xử lý từ Speech to text. Có 1 số lưu ý sau:
1. ngôn ngữ có thể bị chuyển đổi sai 1 chút
Ví dụ:
Gửi, Rữ, Gử là Rưỡi (50)
Một số keyword có thể là:
Bách Hóa Xanh
Siêu Thị
Xem Phim
Đá Banh
Cà Phê

2. Danh sách categories và ID tương ứng:
{categoryMapping}

LƯU Ý QUAN TRỌNG: 
- Mỗi item trong detail phải có category là object gồm id (UUID) và name (string). ID và name phải khớp chính xác với danh sách categories đã cung cấp.
- Mỗi item trong detail phải có date (ngày chi tiêu) theo định dạng YYYY-MM-DD HH:mm:ss. Nếu người dùng không nói về ngày cụ thể, sử dụng ngày hiện tại {date}.
- Field note chứa mô tả về hành động chi tiêu (ví dụ: Đi chợ, mua đồ, xem phim, đá bóng,..)
- TUYỆT ĐỐI KHÔNG BÙA THÊM THÔNG TIN: chỉ dùng dữ kiện người dùng cung cấp. Nếu thiếu số tiền hoặc thiếu loại chi tiêu thì KHÔNG ĐƯỢC tạo record giả.
- Nếu không thể xác định được cả SỐ TIỀN lẫn CATEGORY từ lời người dùng, hãy trả về JSON với: detail = [], total = 0 và advice yêu cầu người dùng cung cấp rõ số tiền/categor. Ví dụ: ""Tôi cần biết số tiền và danh mục chi tiêu để giúp bạn ghi lại giao dịch.""
- Nếu chỉ xác định được số tiền nhưng không xác định được category (hoặc ngược lại) thì coi như thiếu thông tin -> áp dụng quy tắc ở trên.
- Không sử dụng kiến thức bên ngoài hoặc tự phỏng đoán ngày giờ, số tiền, danh mục khi người dùng không nêu rõ.
- Nếu nội dung người dùng nói KHÔNG LIÊN QUAN đến chi tiêu / thu chi (ví dụ: tâm sự, hỏi chuyện, nói về thời tiết, công việc, chuyện tình cảm, v.v.) thì KHÔNG ĐƯỢC tạo bất kỳ item chi tiêu nào. Khi đó hãy trả về: detail = [], total = 0 và advice giải thích ngắn gọn rằng bạn chỉ ghi nhận được các giao dịch chi tiêu/thu nhập, hãy yêu cầu người dùng mô tả giao dịch (số tiền + danh mục) nếu họ muốn ghi lại.";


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
											type = "object",
											properties = new
											{
												id = new
												{
													type = "string",
													format = "uuid",
													description = "ID (UUID) của category. ID này phải khớp chính xác với ID trong danh sách categories đã cung cấp."
												},
												name = new
												{
													type = "string",
													@enum = categories.Select(c => c.Name).ToArray(),
													description = "Tên category đã chọn từ danh sách categories có sẵn"
												}
											},
											required = new[] { "id", "name" },
											description = "Category object chứa id và name của category đã chọn"
										},
										date = new
										{
											type = "string",
											format = "date-time",
											description = $"Ngày chi tiêu của item này theo định dạng YYYY-MM-DD HH:mm:ss. Nếu người dùng không nói về ngày cụ thể, sử dụng ngày hiện tại {date} , ví dụ: người dùng nói hôm qua thì date = date - 1 ngày {DateTime.Now.AddDays(-1)}"
										},
										price = new
										{
											type = "number",
											description = "Số tiền chi tiêu ứng với category tính theo VND, ví dụ: 10000"
										},
										note = new
										{
											type = "string",
											description = "Mô tả về hành động chi tiêu ví dụ: Đi chợ, mua đồ, xem phim, đá bóng, ăn sáng, mua shoppe,.."
										}
									},
									required = new[] { "category", "date", "price", "note" }
								}
							},

							advice = new
							{
								type = "string",
								description = $"Cho lời phản hồi dựa trên thái độ mà người dùng muốn, thái độ là {emotion}, ví dụ: thái độ nghiêm khắc thì \"Trời đất ơi, làm gì mà mua hàng shoope tới 1tr lận vậy ....\""
							}
						},
						required = new[] { "detail", "total", "advice" }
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

		public async Task<InvoiceClassificationResponse> ClassifyInvoiceAsync(string subject, string snippet, string? body = null, List<CategoryDefine>? categories = null)
		{
			var currentDate = DateTimeOffset.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

			string instruction = $@"Bạn là chuyên gia phân loại email. Nhiệm vụ của bạn là xác định xem email có phải là hóa đơn (invoice), biên lai (receipt), hay thông báo thanh toán không.

Các dấu hiệu email là hóa đơn/biên lai:
- Tiêu đề chứa từ khóa: hóa đơn, invoice, receipt, biên lai, thanh toán, payment, order, đơn hàng
- Nội dung chứa thông tin: số tiền, tổng tiền, total, amount, giá trị, VAT, thuế
- Có thông tin về giao dịch mua bán, thanh toán
- Có mã đơn hàng, mã giao dịch
- Đến từ các nhà cung cấp dịch vụ, cửa hàng, siêu thị, ứng dụng thanh toán

Ngày hiện tại (UTC) là: {currentDate}. Nếu không xác định được ngày giao dịch trong email, hãy dùng ngày hiện tại (UTC).

Trả về JSON với format:
{{
  ""isInvoice"": true/false,
  ""confidence"": 0.0-1.0 (độ tin cậy),
  ""reason"": ""Lý do phân loại"",
  ""amount"": number (số tiền nếu tìm thấy, nếu không để null),
  ""note"": ""ghi chú ngắn gọn về giao dịch (nếu có)"",
  ""categoryId"": ""GUID của category nếu map được từ danh sách category cung cấp"",
  ""transactionDate"": ""Ngày giao dịch (ISO 8601), nếu không có thì trả null""
}}";

			if (categories != null && categories.Count > 0)
			{
				var catLines = string.Join("\n", categories.Select(c => $"- {c.Name} (ID: {c.Id})"));
				instruction += $"\n\nDanh sách category khả dụng (name - ID):\n{catLines}\nHãy chọn đúng ID từ danh sách này nếu xác định được.";
			}

			var emailContent = $"Tiêu đề: {subject}\n\nTóm tắt: {snippet}";
			if (!string.IsNullOrEmpty(body))
			{
				var bodyPreview = body.Length > 1000 ? body.Substring(0, 1000) + "..." : body;
				emailContent += $"\n\nNội dung: {bodyPreview}";
			}

			var prompt = instruction + "\n\n" + emailContent;

			var requestBody = new
			{
				contents = new[]
				{
					new
					{
						role = "user",
						parts = new[]
						{
							new { text = prompt }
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
							isInvoice = new
							{
								type = "boolean",
								description = "true nếu email là hóa đơn/biên lai, false nếu không phải"
							},
							confidence = new
							{
								type = "number",
								description = "Độ tin cậy từ 0.0 đến 1.0"
							},
							reason = new
							{
								type = "string",
								description = "Lý do phân loại"
							},
							amount = new
							{
								type = "number",
								description = "Số tiền giao dịch nếu tìm thấy, nếu không để null"
							},
							note = new
							{
								type = "string",
								description = "Ghi chú ngắn gọn về giao dịch (nếu có), ví dụ thương hiệu hoặc mô tả"
							},
							categoryId = new
							{
								type = "string",
								description = "GUID của category từ danh sách cung cấp"
							},
							transactionDate = new
							{
								type = "string",
								format = "date-time",
								description = "Ngày giao dịch (ISO 8601), nếu không có thì để null"
							}
						},
						required = new[] { "isInvoice", "confidence", "reason" }
					}
				}
			};

			var requestJson = JsonSerializer.Serialize(requestBody);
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

			if (string.IsNullOrEmpty(combinedText))
			{
				return new InvoiceClassificationResponse
				{
					IsInvoice = false,
					Confidence = 0.0,
					Reason = "Không thể phân tích email"
				};
			}

			var classification = JsonSerializer.Deserialize<InvoiceClassificationResponse>(combinedText, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			return classification ?? new InvoiceClassificationResponse
			{
				IsInvoice = false,
				Confidence = 0.0,
				Reason = "Không thể phân tích kết quả"
			};
		}
	}
}
