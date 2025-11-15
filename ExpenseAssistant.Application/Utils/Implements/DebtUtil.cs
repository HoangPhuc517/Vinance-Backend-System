namespace ExpenseAssistant.Application.Utils.Implements
{
    public class DebtUtil : IDebtUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DebtUtil> _logger;
        public DebtUtil(IUnitOfWork unitOfWork, ILogger<DebtUtil> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

    }
}
