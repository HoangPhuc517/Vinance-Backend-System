using ExpenseAssistant.Application.Queries.SePay;

namespace ExpenseAssistant.Application.Handlers.SePay
{
	public class GenerateQRCodeQueryHandler : IRequestHandler<GenerateQRCodeQuery, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<GenerateQRCodeQueryHandler> _logger;

        public GenerateQRCodeQueryHandler(
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<GenerateQRCodeQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<string> Handle(GenerateQRCodeQuery request, CancellationToken cancellationToken)
        {
            if (request.Amount <= 0)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, "S? ti?n ph?i l?n h?n 0");
            }

            var userId = _userContextService.GetUserId();
           
            var bank = await _unitOfWork.GetRepository<Bank>()
                .Entities
                .FirstOrDefaultAsync(b => b.UserId == userId, cancellationToken);

            if (bank == null)
            {
                throw new BaseException(StatusCodes.Status404NotFound, "Không có tài kho?n ngân hàng nào ???c tìm th?y.");
            }

            var goalIdBytes = request.SavingGoalId.ToByteArray();
            var hexString = Convert.ToHexString(goalIdBytes);
            
            _logger.LogInformation("SavingGoalId: {SavingGoalId}, Hex: {Hex}", 
                request.SavingGoalId, hexString);
            
            var qrUrl = $"https://qr.sepay.vn/img?acc={Uri.EscapeDataString(bank.SubNumber ?? bank.BankNumber)}&bank={Uri.EscapeDataString(bank.BankName)}&amount={(int)request.Amount}&des={hexString}";

            _logger.LogInformation("Generated QR URL: {QrUrl}", qrUrl);

            return qrUrl;
        }
    }
}

