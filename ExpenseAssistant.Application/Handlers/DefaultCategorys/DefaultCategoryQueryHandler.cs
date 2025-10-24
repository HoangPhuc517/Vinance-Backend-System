using ExpenseAssistant.Application.DTOs.Responses.Category;

namespace ExpenseAssistant.Application.Handlers.DefaultCategorys
{
    public class DefaultCategoryQueryHandler : IRequestHandler<DefaultCategoryQuery, BasePaginatedList<DefaultCategoryResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DefaultCategoryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BasePaginatedList<DefaultCategoryResponse>> Handle(DefaultCategoryQuery defaultCategoryQuery, CancellationToken cancellationToken)
        {
            try
            {
                var request = defaultCategoryQuery.request;
                var listDefaultCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                                                     .GetPaginationWithIncludesAsync
                                                     (
                                                        keyword: request.Keyword,
                                                        predicate: x => !x.DeletedTime.HasValue
                                                                    && (request.CategoryType == null ||
                                                                        x.Type == request.CategoryType.ToString()),
                                                        includes: null,
                                                        pageIndex: request.PageIndex,
                                                        pageSize: request.PageSize,
                                                        orderBy: request.OrderByName != null ? 
                                                                                (x => x.Name) : null,
                                                        isDescending: request.OrderByName ?? false,
                                                        cancellationToken: cancellationToken
                                                     );
                var result = _mapper.Map<BasePaginatedList<DefaultCategoryResponse>>(listDefaultCategory);
                return result;
            }
            catch
            {
                throw;
            }
        }
    }
}
