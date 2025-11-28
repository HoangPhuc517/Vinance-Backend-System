namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DebtListQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper) : IRequestHandler<DebtListQuery, GetListDebtResponse>
    {
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IMapper Mapper => mapper;

        public async Task<GetListDebtResponse> Handle(DebtListQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var filter = request.GetListDebtRequest;
            var response = new GetListDebtResponse();

            var debtRepo = UnitOfWork.GetRepository<Debt>();

            var query = debtRepo.Entities
                                .Where(s =>
                                    s.UserId == userId &&
                                    !s.DeletedTime.HasValue &&
                                    s.IsPaid == filter.IsPaid
                                );

            if (filter.Type != null)
            {
                query = query.Where(s => s.Type == filter.Type.ToString());
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(s =>
                    s.Owner.Contains(search, StringComparison.OrdinalIgnoreCase)
                );
            }

            if (!filter.IsPaid)
            {
                response.TotalAmount = await query.SumAsync(s => s.Remain, cancellationToken);
            }

            var paginatedDebts = await debtRepo.GetPagging(query.OrderByDescending(s => s.CreatedTime), filter.PageIndex, filter.PageSize);

            response.Debts = Mapper.Map<BasePaginatedList<DebtItem>>(paginatedDebts);

            return response;
        }
    }
}
