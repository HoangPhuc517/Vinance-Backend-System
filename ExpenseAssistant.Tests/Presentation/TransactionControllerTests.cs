namespace ExpenseAssistant.Tests.Presentation
{
    public class TransactionControllerTest
    {
        private readonly Mock<ISender> _sender;
        private readonly Mock<IWhisperService> _whisper;
        private readonly TransactionController _controller;

        public TransactionControllerTest()
        {
            _sender = new Mock<ISender>();
            _whisper = new Mock<IWhisperService>();
            _controller = new TransactionController(_sender.Object, _whisper.Object);
        }

        // ---------------------------------------------------------
        // 1. CREATE EXPENSE
        // ---------------------------------------------------------
        [Fact]
        public async Task CreateExpense_ReturnsGuid()
        {
            var request = new CreateExpenseRequest();
            var expected = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<CreateExpenseCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.CreateExpense(request);

            Assert.Equal(expected, result.Value);
            _sender.Verify(x => x.Send(It.IsAny<CreateExpenseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 2. OCR EXPENSE
        // ---------------------------------------------------------
        [Fact]
        public async Task ExpenseOcr_ReturnsOcrResponse()
        {
            var file = new OcrExpenseRequest
            {
                Invoice = new FormFile(new MemoryStream(), 0, 100, "file", "test.png")
            };

            var expected = new ExpenseOcrResponse { Amount = 123 };

            _sender.Setup(x => x.Send(It.IsAny<OcrExpenseCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.ExpenseOcr(file);

            Assert.Equal(expected.Amount, result.Value.Amount);
            _sender.Verify(x => x.Send(It.IsAny<OcrExpenseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 3. UPDATE EXPENSE
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdateExpense_ReturnsBool()
        {
            var request = new UpdateExpenseRequest();
            var id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<UpdateExpenseCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.UpdateExpense(request, id);

            Assert.True(result.Value);
            _sender.Verify(x => x.Send(It.IsAny<UpdateExpenseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 4. DELETE EXPENSE
        // ---------------------------------------------------------
        [Fact]
        public async Task DeleteExpense_ReturnsBool()
        {
            var id = Guid.NewGuid();

            _sender.Setup(x => x.Send(It.IsAny<DeleteExpenseCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

            var result = await _controller.DeleteExpense(id);

            Assert.True(result.Value);
            _sender.Verify(x => x.Send(It.IsAny<DeleteExpenseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 5. GET EXPENSE LIST
        // ---------------------------------------------------------
        [Fact]
        public async Task GetExpenseList_ReturnsOverview()
        {
            var request = new ExpenseRequest();
            var expected = new OverviewTransactionReponse { Balance = 100 };

            _sender.Setup(x => x.Send(It.IsAny<ExpenseListQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetExpenseList(request);

            Assert.Equal(expected.Balance, result.Value.Balance);
            _sender.Verify(x => x.Send(It.IsAny<ExpenseListQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 6. GET EXPENSE DETAIL
        // ---------------------------------------------------------
        [Fact]
        public async Task GetExpenseById_ReturnsDetail()
        {
            var id = Guid.NewGuid();
            var expected = new ExpenseDetailResponse { Amount = 50000 };

            _sender.Setup(x => x.Send(It.IsAny<ExpenseDetailQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetExpenseById(id);

            Assert.Equal(expected.Amount, result.Value.Amount);
            _sender.Verify(x => x.Send(It.IsAny<ExpenseDetailQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 7. SPEECH TO TEXT
        // ---------------------------------------------------------
        [Fact]
        public async Task SpeechToText_ReturnsOk()
        {
            var audio = new FormFile(new MemoryStream(), 0, 100, "audio", "test.wav");

            _whisper.Setup(x => x.TranscribeAsync(audio))
                    .ReturnsAsync("hello world");

            var result = await _controller.SpeechToText(audio) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal("hello world", result.Value.GetType().GetProperty("text").GetValue(result.Value, null));

            _whisper.Verify(x => x.TranscribeAsync(audio), Times.Once);
        }

        [Fact]
        public async Task SpeechToText_Throws_WhenAudioNull()
        {
            await Assert.ThrowsAsync<BaseException>(() => _controller.SpeechToText(null));
        }

        // ---------------------------------------------------------
        // 8. TEXT PARSER
        // ---------------------------------------------------------
        [Fact]
        public async Task TextToJson_ReturnsJsonString()
        {
            var request = new TextToJsonRequest { Promp = "Chi 50k" };
            var expected = "{\"amount\":50000}";

            _sender.Setup(x => x.Send(It.IsAny<TextToTransactionCommand>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.TextToJson(request);

            Assert.Equal(expected, result);
            _sender.Verify(x => x.Send(It.IsAny<TextToTransactionCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
