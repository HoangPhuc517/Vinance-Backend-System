
namespace ExpenseAssistant.Application.Handlers.WalletTypes
{
    public class CreateWalletTypeCommandHandler : IRequestHandler<CreateWalletTypeCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateWalletTypeCommandHandler> _logger;

        public CreateWalletTypeCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<CreateWalletTypeCommandHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(CreateWalletTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkExisting = await _unitOfWork.GetRepository<WalletType>()
                    .Entities
                    .AnyAsync(wt => wt.Name.ToLower() == request.WalletTypeRequest.Name.ToLower()
                                 && !wt.DeletedTime.HasValue, 
                             cancellationToken);

                if (checkExisting)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageWalletTypeNameExisted);
                }

                var walletType = _mapper.Map<WalletType>(request.WalletTypeRequest);

                await _unitOfWork.GetRepository<WalletType>().InsertAsync(walletType);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while CREATING WalletType.");
                throw;
            }
        }
    }
}
