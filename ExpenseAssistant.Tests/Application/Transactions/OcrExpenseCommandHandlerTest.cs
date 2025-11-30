using ExpenseAssistant.Application.Services;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class OcrExpenseCommandHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategory;
        private readonly Mock<IOcrService> _mockOcrService;
        private readonly Mock<IFeaturePermissionUtil> _mockFeaturePermissionUtil;
        private readonly ILogger<OcrExpenseCommandHandler> _logger;

        private readonly OcrExpenseCommandHandler _handler;

        private readonly Guid _userId = Guid.NewGuid();

        public OcrExpenseCommandHandlerTest()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockCategory = new Mock<ICategoryUtil>();
            _mockOcrService = new Mock<IOcrService>();
            _mockFeaturePermissionUtil = new Mock<IFeaturePermissionUtil>();

            _logger = LoggerFactory.CreateLogger<OcrExpenseCommandHandler>();

            _handler = new OcrExpenseCommandHandler(
                _logger,
                _mockOcrService.Object,
                _mockUser.Object,
                _mockCategory.Object,
                _mockFeaturePermissionUtil.Object
            );
        }

        private IFormFile CreateFakeFormFile()
        {
            var bytes = new byte[] { 1, 2, 3 };
            var stream = new MemoryStream(bytes);
            return new FormFile(stream, 0, bytes.Length, "file", "invoice.png")
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_When_UserIdIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var cmd = new OcrExpenseCommand(CreateFakeFormFile());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            (await act.Should().ThrowAsync<BaseException>())
                .Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturn_OcrResult_Success()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            var cateList = new List<CategoryLookupResponse>
            {
                new CategoryLookupResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Food",
                    Icon = "icon",
                    Type = "Expense"
                }
            };

            _mockCategory.Setup(c => c.GetCategoriesByUserIdAsync(_userId))
                         .ReturnsAsync(cateList);

            var ocrResult = new ExpenseOcrResponse
            {
                Note = "Cafe",
                Amount = 50000,
                Currency = "VND",
                TransactionDate = DateTimeOffset.UtcNow,
                CategoryInfo = new CategoryInfo
                {
                    Id = cateList[0].Id,
                    Name = "Food",
                    Icon = "icon",
                    Type = "Expense"
                }
            };

            _mockOcrService.Setup(s =>
                s.ExpenseOcrProcess(It.IsAny<IFormFile>(), It.IsAny<List<CategoryLookupResponse>>()))
                .ReturnsAsync(ocrResult);

            _mockFeaturePermissionUtil.Setup(s =>
                s.IncrementFeatureUsageAsync(_userId, It.IsAny<FeatureType>()))
                .Returns(Task.CompletedTask);

            var cmd = new OcrExpenseCommand(CreateFakeFormFile());

            var result = await _handler.Handle(cmd, default);

            result.Should().NotBeNull();
            result.Note.Should().Be("Cafe");
            result.Amount.Should().Be(50000);
            result.Currency.Should().Be("VND");
            result.CategoryInfo.Name.Should().Be("Food");
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_When_OcrServiceThrowsBaseException()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            var cateList = new List<CategoryLookupResponse>();
            _mockCategory.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                         .ReturnsAsync(cateList);

            _mockOcrService.Setup(s =>
                    s.ExpenseOcrProcess(
                        It.IsAny<IFormFile>(),
                        It.IsAny<List<CategoryLookupResponse>>()))
                .ThrowsAsync(new BaseException(400, "OCR error"));

            var cmd = new OcrExpenseCommand(CreateFakeFormFile());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            (await act.Should().ThrowAsync<BaseException>())
                .Which.ErrorCode.Should().Be(400);
        }

        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_When_OcrServiceThrowsGeneralException()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            var cateList = new List<CategoryLookupResponse>
            {
                new CategoryLookupResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Food",
                    Icon = "icon",
                    Type = "Expense"
                }
            };

            _mockCategory.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                         .ReturnsAsync(cateList);

            _mockOcrService.Setup(x =>
                x.ExpenseOcrProcess(
                    It.IsAny<IFormFile>(),
                    It.IsAny<List<CategoryLookupResponse>>()))
                .ThrowsAsync(new Exception("Unexpected"));

            var cmd = new OcrExpenseCommand(CreateFakeFormFile());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            await act.Should().ThrowAsync<Exception>();
        }
    }
}
