using ExpenseAssistant.Domain.Options;
using ExpenseAssistant.Infrastructure.Services;
using Microsoft.Extensions.Options;
using Moq.Protected;
using System.Net;

namespace ExpenseAssistant.Tests.Infrastructure.Services
{
    public class OcrServiceTest
    {
        private readonly Mock<HttpMessageHandler> _handler;
        private readonly HttpClient _httpClient;
        private readonly IOptions<OcrModuleOptions> _options;
        private readonly Mock<ILogger<OcrService>> _logger;
        private readonly OcrService _service;

        public OcrServiceTest()
        {
            _handler = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_handler.Object);

            _options = Options.Create(new OcrModuleOptions
            {
                OCRUrl = "http://fake-ocr/test"
            });

            _logger = new Mock<ILogger<OcrService>>();

            _service = new OcrService(_httpClient, _options, _logger.Object);
        }

        // ------------------------------------------------------------
        // 1. ERROR: File null -> throw BaseException
        // ------------------------------------------------------------
        [Fact]
        public async Task ExpenseOcrProcess_ShouldThrow_WhenFileIsNull()
        {
            var categories = new List<CategoryLookupResponse>
            {
                new() { Id = Guid.NewGuid(), Name = "Food" }
            };

            await Assert.ThrowsAsync<BaseException>(() =>
                _service.ExpenseOcrProcess(null!, categories));
        }

        // ------------------------------------------------------------
        // 2. ERROR: Category empty -> throw BaseException
        // ------------------------------------------------------------
        [Fact]
        public async Task ExpenseOcrProcess_ShouldThrow_WhenCategoriesEmpty()
        {
            var file = CreateFakeFile();

            await Assert.ThrowsAsync<BaseException>(() =>
                _service.ExpenseOcrProcess(file, new List<CategoryLookupResponse>()));
        }

        // ------------------------------------------------------------
        // 3. ERROR: NeedRescan = true -> throw BaseException
        // ------------------------------------------------------------
        [Fact]
        public async Task ExpenseOcrProcess_ShouldThrow_WhenNeedRescanTrue()
        {
            var file = CreateFakeFile();
            var categories = FakeCategories();

            var json = """
            {
                "NeedRescan": "true"
            }
            """;

            SetupHttp(json, HttpStatusCode.OK);

            await Assert.ThrowsAsync<BaseException>(() =>
                _service.ExpenseOcrProcess(file, categories));
        }

        // ------------------------------------------------------------
        // 4. ERROR: Flask trả lỗi 500 -> throw BaseException
        // ------------------------------------------------------------
        [Fact]
        public async Task ExpenseOcrProcess_ShouldThrow_WhenHttpNotSuccess()
        {
            var file = CreateFakeFile();
            var categories = FakeCategories();

            SetupHttp("Server error", HttpStatusCode.InternalServerError);

            await Assert.ThrowsAsync<BaseException>(() =>
                _service.ExpenseOcrProcess(file, categories));
        }

        // ------------------------------------------------------------
        // 5. SUCCESS: Map đầy đủ các field
        // ------------------------------------------------------------
        [Fact]
        public async Task ExpenseOcrProcess_ShouldReturnParsedResult()
        {
            // Force culture để tránh lỗi parse số
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

            var cateId = Guid.NewGuid();

            var file = CreateFakeFile();
            var categories = new List<CategoryLookupResponse>
            {
                new()
                {
                    Id = cateId,
                    Name = "Food",
                    Type = "expense",
                    Icon = "🍔"
                }
            };

                    var json = $$"""
            {
                "Note": "Lunch",
                "Currency": "USD",
                "Amount": "12.5",
                "TransactionDate": "2024-01-10",
                "CategoryId": "{{cateId}}",
                "NeedRescan": "false"
            }
            """;

            SetupHttp(json, HttpStatusCode.OK);

            var result = await _service.ExpenseOcrProcess(file, categories);

            Assert.Equal("Lunch", result.Note);
            Assert.Equal("USD", result.Currency);
            Assert.Equal(12.5m, result.Amount);

            var expectedDateUtc = new DateTimeOffset(2024, 1, 10, 0, 0, 0, TimeSpan.Zero);
            Assert.Equal(expectedDateUtc.Date, result.TransactionDate.Date);

            Assert.Equal(cateId, result.CategoryInfo.Id);
            Assert.Equal("Food", result.CategoryInfo.Name);
            Assert.Equal("expense", result.CategoryInfo.Type);
            Assert.Equal("🍔", result.CategoryInfo.Icon);
        }       

        // ------------------------------------------------------------
        // Helper: Fake file
        // ------------------------------------------------------------
        private IFormFile CreateFakeFile()
        {
            var stream = new MemoryStream(Encoding.UTF8.GetBytes("fake file"));
            return new FormFile(stream, 0, stream.Length, "invoice", "invoice.jpg")
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };
        }

        // Helper: Fake categories
        private List<CategoryLookupResponse> FakeCategories()
        {
            return new()
            {
                new() { Id = Guid.NewGuid(), Name = "Food" }
            };
        }

        // Helper: Mock HTTP response
        private void SetupHttp(string json, HttpStatusCode status)
        {
            _handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = status,
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });
        }
    }
}
