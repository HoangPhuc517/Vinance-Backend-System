
namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class CategoriesForBubblesQueryHandler : IRequestHandler<CategoriesForBubblesQuery, Dictionary<string, List<CategoryIsParentResponse>>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<CategoriesForBubblesQueryHandler> _logger;
        public CategoriesForBubblesQueryHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<CategoriesForBubblesQueryHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
        }
        public async Task<Dictionary<string, List<CategoryIsParentResponse>>> Handle(CategoriesForBubblesQuery request, CancellationToken cancellationToken)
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
                    .AsQueryable()
                    .Where(_ => _.Type == CategoryType.InternalTransferOut.ToString()
                             || _.Type == CategoryType.Expense.ToString()
                             || _.Type == CategoryType.Lend.ToString()
                             || _.Type == CategoryType.Repay.ToString()
                             || _.Type == CategoryType.TransferSaving.ToString());

                // Lọc theo SearchName nếu có
                if (!string.IsNullOrWhiteSpace(request.CategoryName))
                {
                    var search = request.CategoryName.Trim().ToLower();
                    defaultQuery = defaultQuery.Where(c => c.Name.ToLower().Contains(search));
                }

                defaultQuery = defaultQuery.Where(c => !c.ParentId.HasValue);

                var defaultCategories = await defaultQuery.ToListAsync(cancellationToken);

                var defCateResult = _mapper.Map<List<CategoryIsParentResponse>>(defaultCategories);

                foreach (var cate in defCateResult)
                {
                    cate.Children = cate.Children.OrderByDescending(_ => _.CreatedTime).ToList();
                }

                categoriesResult.AddRange(defCateResult);

                // ========== Personal Categories ==========
                var personalQuery = _unitOfWork.GetRepository<PersonalCategory>()
                    .Entities
                    .Where(c => c.UserId == userId)
                    .Include(c => c.Children)
                    .AsQueryable()
                    .Where(_ => _.Type == CategoryType.InternalTransferOut.ToString()
                             || _.Type == CategoryType.Expense.ToString()
                             || _.Type == CategoryType.Lend.ToString()
                             || _.Type == CategoryType.Repay.ToString()
                             || _.Type == CategoryType.TransferSaving.ToString());

                // Lọc theo SearchName nếu có
                if (!string.IsNullOrWhiteSpace(request.CategoryName))
                {
                    var search = request.CategoryName.Trim().ToLower();
                    personalQuery = personalQuery.Where(c => c.Name.ToLower().Contains(search));
                }

                personalQuery = personalQuery.Where(c => !c.ParentId.HasValue && !c.DefaultParentId.HasValue);

                var personalCategories = await personalQuery.ToListAsync(cancellationToken);

                var personalCateResult = _mapper.Map<List<CategoryIsParentResponse>>(personalCategories);

                foreach (var cate in personalCateResult)
                {
                    cate.Children.OrderByDescending(_ => _.CreatedTime).ToList();
                }

                categoriesResult.AddRange(personalCateResult);

                categoriesResult = categoriesResult.OrderByDescending(c => c.CreatedTime).ToList();

                // ========== Kết quả cuối ==========
                if (!categoriesResult.Any())
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                // Helper function to map Type string to Vietnamese display name
                string GetGroupKey(string type)
                {
                    // Note: Ensure these string matches exactly what .ToString() returns for your Enum
                    if (type == CategoryType.InternalTransferOut.ToString()) return "Chuyển tiền giữa các ví";
                    if (type == CategoryType.Expense.ToString()) return "Chi tiêu";
                    if (type == CategoryType.Lend.ToString()) return "Cho vay";
                    if (type == CategoryType.Repay.ToString()) return "Trả nợ";
                    if (type == CategoryType.TransferSaving.ToString()) return "Gửi tiền tiết kiệm";

                    return "Khác"; 
                }

                var result = categoriesResult
                    .OrderByDescending(c => c.CreatedTime) 
                    .GroupBy(c => GetGroupKey(c.Type))     
                    .ToDictionary(g => g.Key, g => g.ToList()); 

                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING categories for bubbles.");
                throw;
            }
        }
    }
}
