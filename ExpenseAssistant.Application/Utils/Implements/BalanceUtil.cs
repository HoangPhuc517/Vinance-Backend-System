
namespace ExpenseAssistant.Application.Utils.Implements
{
    public class BalanceUtil : IBalanceUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BalanceUtil> _logger;
        public BalanceUtil(IUnitOfWork unitOfWork, ILogger<BalanceUtil> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task AdjustBalanceAsync(Guid userId, decimal number, BalanceEnum sign)
        {
            try
            {
                var user = await _unitOfWork.GetRepository<User>()
                                    .Entities
                                    .FirstOrDefaultAsync(u => u.Id == userId 
                                                           && !u.DeletedTime.HasValue);
                if (user == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.USER_NOT_FOUND);
                }
                if (sign == BalanceEnum.Plus)
                {
                    user.Balance += number;
                }
                else if (sign == BalanceEnum.Minus)
                {
                    user.Balance -= number;
                }
                await _unitOfWork.GetRepository<User>().UpdateAsync(user);
            }
            catch (BaseException ex)
            {
                _logger.LogError(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while ADJUSTING balance.");
                throw;
            }
        }
    }
}
