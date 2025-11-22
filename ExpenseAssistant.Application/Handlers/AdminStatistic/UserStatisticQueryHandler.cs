namespace ExpenseAssistant.Application.Handlers.AdminStatistic
{
    public class UserStatisticQueryHandler(ILogger<UserStatisticQueryHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<UserStatisticQuery, UserStatisticResponse>
    {
        private ILogger<UserStatisticQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;
    
public async Task<UserStatisticResponse> Handle(UserStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var now = DateTimeOffset.UtcNow;
                var timeRange = now.AddDays(-90);

                var totalUsers = await UnitOfWork.GetRepository<User>().
                    Entities.
                    Where(u => !u.DeletedTime.HasValue).
                    CountAsync(cancellationToken);
                var activeUsers = await UnitOfWork.GetRepository<User>().
                    Entities.
                    Where(u => !u.DeletedTime.HasValue && u.LastAccessTime > timeRange).
                    CountAsync(cancellationToken);

                var inactiveUsers = totalUsers - activeUsers;

                var enable2FAUsers = await UnitOfWork.GetRepository<User>().
                    Entities.
                    Where(u => !u.DeletedTime.HasValue && u.TwoFactorEnabled).
                    CountAsync(cancellationToken);

                var response = new UserStatisticResponse
                {
                    TotalUsers = totalUsers,
                    ActiveUsers = activeUsers,
                    Enabled2FAUsers = enable2FAUsers,
                    InactiveUsers = inactiveUsers
                };

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error occurred while handling UserStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
