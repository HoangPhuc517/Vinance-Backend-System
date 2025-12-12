namespace ExpenseAssistant.Application.Handlers.SystemConfigs
{
    public class CreateSystemConfigCommandHandler : IRequestHandler<CreateSystemConfigCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateSystemConfigCommandHandler> _logger;
        public CreateSystemConfigCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateSystemConfigCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task Handle(CreateSystemConfigCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var systemConfig = _mapper.Map<SystemConfig>(request.ConfigSystemRequest);
                await _unitOfWork.GetRepository<SystemConfig>().InsertAsync(systemConfig);
                await _unitOfWork.SaveAsync();

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while CREATING SystemConfigs");
                throw;
            }
        }
    }
}
