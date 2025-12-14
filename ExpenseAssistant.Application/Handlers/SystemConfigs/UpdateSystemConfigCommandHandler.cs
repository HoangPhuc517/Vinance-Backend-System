namespace ExpenseAssistant.Application.Handlers.SystemConfigs
{
    public class UpdateSystemConfigCommandHandler : IRequestHandler<UpdateSystemConfigCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateSystemConfigCommandHandler> _logger;
        private readonly IConfigSystemUtil _configSystemUtil;

        public UpdateSystemConfigCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateSystemConfigCommandHandler> logger, IConfigSystemUtil configSystemUtil)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _configSystemUtil = configSystemUtil;
        }

        public async Task Handle(UpdateSystemConfigCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<SystemConfig>();
                var systemConfig = await repo.Entities
                                             .AsNoTracking()
                                             .FirstOrDefaultAsync(x => x.Key == request.Key);
                if (systemConfig == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                await _configSystemUtil.SetAsync(request.Key, request.Value);
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING SystemConfigs");
                throw;
            }
        }
    }
}
