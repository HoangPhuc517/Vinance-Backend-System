using Bogus.DataSets;
using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.DTOs.Responses.Expense;
using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Net.Http.Headers;
using static System.Net.Mime.MediaTypeNames;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class OcrService : IOcrService
    {
		private readonly OcrOptions _ocrOptions;
		private readonly HttpClient _httpClient;

		public OcrService(HttpClient httpClient, IOptions<OcrOptions> ocrOptions)
		{
            _httpClient = httpClient;
            _ocrOptions = ocrOptions.Value;
        }

		public async Task<ExpenseOcrResponse> ExpenseOcrProcess(IFormFile invoiceFile, List<CategoryLookupResponse> categories)
		{
			if (invoiceFile == null || invoiceFile.Length == 0 || categories.Count == 0)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);
            }
			try
			{

                var categoriesRequest = categories.Select(
                    c => new
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Type = c.Type,
                        Icon = c.Icon
                    }).ToList();

                var categoriesJson = JsonSerializer.Serialize(categoriesRequest);

                // 1️. Chuẩn bị multipart form gửi sang Flask
                using var ms = new MemoryStream();
                await invoiceFile.CopyToAsync(ms);
                ms.Position = 0;

                using var form = new MultipartFormDataContent();
                var fileContent = new StreamContent(ms);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(invoiceFile.ContentType);
                form.Add(fileContent, "image", invoiceFile.FileName);

                // 🧩 Thêm danh sách categories
                form.Add(new StringContent(categoriesJson), "categories");

                // 2️. Gửi request đến Flask server
                var response = await _httpClient.PostAsync(_ocrOptions.OCRUrl, form);
                var result = await response.Content.ReadAsStringAsync();

                // 3️. Nếu Flask lỗi → trả về thông tin lỗi
                if (!response.IsSuccessStatusCode)
                    throw new BaseException((int)response.StatusCode, result);

                // 4️. Parse kết quả trả về từ Flask
                using var jsonDoc = JsonDocument.Parse(result);
                var root = jsonDoc.RootElement;

                var note = root.GetPropertyOrNull("Note");
                var currency = root.GetPropertyOrNull("Currency");
                var amountStr = root.GetPropertyOrNull("Amount");
                var dateStr = root.GetPropertyOrNull("TransactionDate");
                var categoryIdStr = root.GetPropertyOrNull("categoryId");

                decimal.TryParse(amountStr, out var amount);
                DateTimeOffset.TryParse(dateStr, out var transactionDate);

                var expenseOcrResponse = new ExpenseOcrResponse
                {
                    Note = note,
                    Currency = currency,
                    Amount = amount,
                    TransactionDate = transactionDate.Date
                };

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
            catch
			{
                throw;
            }
        }
    }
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
