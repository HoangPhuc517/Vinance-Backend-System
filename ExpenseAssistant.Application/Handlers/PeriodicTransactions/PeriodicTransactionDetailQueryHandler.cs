
namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class PeriodicTransactionDetailQueryHandler : IRequestHandler<PeriodicTransactionDetailQuery, PeriodicTransactionResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PeriodicTransactionDetailQueryHandler> _logger;
        private readonly ICategoryUtil _categoryUtil;

		public PeriodicTransactionDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PeriodicTransactionDetailQueryHandler> logger, ICategoryUtil categoryUtil)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_logger = logger;
			_categoryUtil = categoryUtil;
		}

		public async Task<PeriodicTransactionResponse> Handle(PeriodicTransactionDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var periodicTransaction = await _unitOfWork.GetRepository<PeriodicTransaction>()
                                                     .FirstOrDefaultWithIncludesAsync(_ => _.Id == request.Id
                                                                                        && !_.DeletedTime.HasValue);

                if (periodicTransaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

				var cate = await _categoryUtil.GetCategoryAsync(periodicTransaction.CategoryId);

				var response = _mapper.Map<PeriodicTransactionResponse>(periodicTransaction);

                response.Category = new CategoryInfo
                {
					Id = cate.Id,
					Name = cate.Name,
					Icon = cate.Icon,
					Type = cate.Type
				};

                return response;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING periodic detail transactions.");
                throw;
            }
        }
    }
}
