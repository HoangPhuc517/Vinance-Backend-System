using ExpenseAssistant.Application.Queries.Budget;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Entities;
using Microsoft.AspNetCore.Http;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetDetailQueryHandler : IRequestHandler<BudgetDetailQuery, GetBudgetDetailResponse>
    {
        private readonly ILogger<BudgetDetailQueryHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBudgetUtil _budgetService;

        public BudgetDetailQueryHandler(ILogger<BudgetDetailQueryHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper, IBudgetUtil budgetService)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _budgetService = budgetService;
        }

        public async Task<GetBudgetDetailResponse> Handle(BudgetDetailQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var budget = await _unitOfWork.GetRepository<Budget>()
                .Entities
                .Where(s =>
                    s.Id == request.Id &&
                    s.UserId == userId &&
                    !s.DeletedTime.HasValue)
                .FirstOrDefaultAsync(cancellationToken);

            if (budget == null)
                throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            var result = await _budgetService.GetBudgetDetail(budget, cancellationToken);

            var defaultCat = await _unitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .Where(s => s.Id == budget.CategoryId)
                .Select(s => new { s.Name, s.Icon })
                .FirstOrDefaultAsync(cancellationToken);

            if (defaultCat != null)
            {
                result.CategoryName = defaultCat.Name;
                result.CategoryIcon = defaultCat.Icon;
            }
            else
            {
                var personalCat = await _unitOfWork.GetRepository<PersonalCategory>()
                    .Entities
                    .Where(s => s.Id == budget.CategoryId && s.UserId == userId)
                    .Select(s => new { s.Name, s.Icon })
                    .FirstOrDefaultAsync(cancellationToken);

                result.CategoryName = personalCat?.Name ?? "Không xác định";
                result.CategoryIcon = personalCat?.Icon ?? "❓";
            }

            return result;
        }
    }
}
