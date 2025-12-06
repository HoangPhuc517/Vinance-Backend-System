using System.Net.Http.Headers;

namespace ExpenseAssistant.Infrastructure.Services
{
    public class OcrService : IOcrService
    {
        private readonly OcrModuleOptions _aiModuleOptions;
        private readonly HttpClient _httpClient;
        private readonly ILogger<OcrService> _logger;

        public OcrService(HttpClient httpClient, IOptions<OcrModuleOptions> aiModuleOptions, ILogger<OcrService> logger)
        {
            _httpClient = httpClient;
            _aiModuleOptions = aiModuleOptions.Value;
            _logger = logger;
        }

        public async Task<ExpenseOcrResponse> ExpenseOcrProcess(IFormFile invoiceFile, List<CategoryLookupResponse> categories)
        {
            if (invoiceFile == null || invoiceFile.Length == 0 || categories == null || categories.Count == 0)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            try
            {
                // Chuẩn bị danh sách categories gửi sang Flask
                var categoriesRequest = categories.Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Type,
                    c.Icon
                }).ToList();

                var categoriesJson = JsonSerializer.Serialize(categoriesRequest);

                // 1️. Chuẩn bị multipart form
                using var ms = new MemoryStream();
                await invoiceFile.CopyToAsync(ms);
                ms.Position = 0;

                using var form = new MultipartFormDataContent();
                var fileContent = new StreamContent(ms);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(invoiceFile.ContentType);
                form.Add(fileContent, "image", invoiceFile.FileName);
                form.Add(new StringContent(categoriesJson), "categories");

                // 2️. Gửi request đến Flask OCR server
                var response = await _httpClient.PostAsync(_aiModuleOptions.OCRUrl, form);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("OCR server error: {Result}", result);
                    throw new BaseException((int)response.StatusCode, result);
                }

                // 3️. Parse JSON kết quả từ Flask
                using var jsonDoc = JsonDocument.Parse(result);
                var root = jsonDoc.RootElement;

                var note = root.GetPropertyOrNull("Note");
                var currency = root.GetPropertyOrNull("Currency");
                var amountStr = root.GetPropertyOrNull("Amount");
                var dateStr = root.GetPropertyOrNull("TransactionDate");
                var categoryIdStr = root.GetPropertyOrNull("CategoryId");
                var needRescan = root.GetPropertyOrNull("NeedRescan");

                // 4️. Khởi tạo kết quả (đã có default sẵn)
                var expenseOcrResponse = new ExpenseOcrResponse();

                // Gán giá trị hợp lệ
                if (!string.IsNullOrWhiteSpace(note))
                    expenseOcrResponse.Note = note;

                if (!string.IsNullOrWhiteSpace(currency))
                    expenseOcrResponse.Currency = currency;

                if (decimal.TryParse(amountStr, out var amount))
                    expenseOcrResponse.Amount = amount;

                if (DateTime.TryParse(dateStr, out var transactionDate))
                {
                    var fixedDate = new DateTimeOffset(transactionDate, TimeSpan.FromHours(0));
                    expenseOcrResponse.TransactionDate = fixedDate.Date;
                }

                if (bool.TryParse(needRescan, out var rescan))
                {
                    if (rescan) throw new BaseException(StatusCodes.Status400BadRequest, "Không thể lấy được tổng giá tiền hóa đơn!!!");
                }

                    // 5️. Ánh xạ Category nếu có
                    var cate = categories.FirstOrDefault(c => c.Id.ToString() == categoryIdStr);
                if (cate != null)
                {
                    expenseOcrResponse.CategoryInfo.Id = cate.Id;
                    expenseOcrResponse.CategoryInfo.Name = cate.Name;
                    expenseOcrResponse.CategoryInfo.Type = cate.Type;
                    expenseOcrResponse.CategoryInfo.Icon = cate.Icon;
                }

                return expenseOcrResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xử lý OCR");
                throw;
            }
        }
    }

    // Extension hỗ trợ đọc JSON an toàn
    public static class JsonElementExtensions
    {
        public static string? GetPropertyOrNull(this JsonElement element, string propertyName)
        {
            if (element.TryGetProperty(propertyName, out var prop))
                return prop.ValueKind == JsonValueKind.Null ? null : prop.ToString();
            return null;
        }
    }
}
