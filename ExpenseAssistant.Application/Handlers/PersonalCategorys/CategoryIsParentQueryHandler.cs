namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class CategoryIsParentQueryHandler : IRequestHandler<CategoryIsParentQuery, List<CategoryIsParentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<CategoryIsParentQueryHandler> _logger;

        public CategoryIsParentQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<CategoryIsParentQueryHandler> logger,
            IUserContextService userContextService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
            _mapper = mapper;
        }

        public async Task<List<CategoryIsParentResponse>> Handle(CategoryIsParentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var categoriesResult = new List<CategoryIsParentResponse>();

                // ========== Default Categories ==========
                var defaultQuery = _unitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Include(c => c.Children)
                    .Include(c => c.PersonalCategories.Where(pc => pc.UserId == userId))
                    .AsQueryable();

                // Lọc theo Type nếu có
                if (request.CategoryType != null)
                {
                    if (request.CategoryType == GetCateType.Debt)
                    {
                        defaultQuery = defaultQuery.Where(c => c.Type == CategoryType.Borrow.ToString()
                                                              || c.Type == CategoryType.Lend.ToString()
                                                              || c.Type == CategoryType.Repay.ToString()
                                                              || c.Type == CategoryType.DebtCollection.ToString());
                    }
                    else defaultQuery = defaultQuery.Where(c => c.Type == request.CategoryType.ToString());
                }

                // Lọc theo SearchName nếu có
                if (!string.IsNullOrWhiteSpace(request.CategoryName))
                {
                    var search = request.CategoryName.Trim().ToLower();
                    defaultQuery = defaultQuery.Where(c => c.Name.ToLower().Contains(search));
                }

                // Lọc theo CategoryId (gốc / con)
                if (request.CategoryId == null)
                {
                    defaultQuery = defaultQuery.Where(c => !c.ParentId.HasValue);
                }
                else
                {
                    defaultQuery = defaultQuery.Where(c => c.ParentId == request.CategoryId);
                }

                var defaultCategories = await defaultQuery.ToListAsync(cancellationToken);

                var defCateResult = _mapper.Map<List<CategoryIsParentResponse>>(defaultCategories);

                foreach( var cate in defCateResult)
                {
                    cate.Children = request.IsOrderByTime != false
                    ? cate.Children.OrderBy(_ => _.CreatedTime).ToList()
                    : cate.Children.OrderByDescending(_ => _.CreatedTime).ToList();
                }

                categoriesResult.AddRange(defCateResult);

                // ========== Personal Categories ==========
                var personalQuery = _unitOfWork.GetRepository<PersonalCategory>()
                    .Entities
                    .Where(c => c.UserId == userId)
                    .Include(c => c.Children)
                    .AsQueryable();

                // Lọc theo Type nếu có
                if (request.CategoryType != null)
                {
                    if (request.CategoryType == GetCateType.Debt)
                    {
                        personalQuery = personalQuery.Where(c => c.Type == CategoryType.Borrow.ToString() 
                                                              || c.Type == CategoryType.Lend.ToString()
                                                              || c.Type == CategoryType.Repay.ToString()
                                                              || c.Type == CategoryType.DebtCollection.ToString());
                    }

                    else personalQuery = personalQuery.Where(c => c.Type == request.CategoryType.ToString());
                }

                // Lọc theo SearchName nếu có
                if (!string.IsNullOrWhiteSpace(request.CategoryName))
                {
                    var search = request.CategoryName.Trim().ToLower();
                    personalQuery = personalQuery.Where(c => c.Name.ToLower().Contains(search));
                }

                // Lọc theo CategoryId (gốc / con)
                if (request.CategoryId == null)
                {
                    personalQuery = personalQuery.Where(c => !c.ParentId.HasValue && !c.DefaultParentId.HasValue);
                }
                else
                {
                    personalQuery = personalQuery.Where(c =>
                        c.ParentId == request.CategoryId ||
                        c.DefaultParentId == request.CategoryId);
                }

                var personalCategories = await personalQuery.ToListAsync(cancellationToken);

                var personalCateResult = _mapper.Map<List<CategoryIsParentResponse>>(personalCategories);

                foreach (var cate in personalCateResult)
                {
                    cate.Children = request.IsOrderByTime != false
                    ? cate.Children.OrderBy(_ => _.CreatedTime).ToList()
                    : cate.Children.OrderByDescending(_ => _.CreatedTime).ToList();
                }

                categoriesResult.AddRange(personalCateResult);

                categoriesResult = request.IsOrderByTime != false
                    ? categoriesResult.OrderBy(_ => _.CreatedTime).ToList()
                    : categoriesResult.OrderByDescending(c => c.CreatedTime).ToList();

                // ========== Kết quả cuối ==========
                if (!categoriesResult.Any())
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                return categoriesResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CategoryIsParentQueryHandler");
                throw;
            }
        }
    }
}
