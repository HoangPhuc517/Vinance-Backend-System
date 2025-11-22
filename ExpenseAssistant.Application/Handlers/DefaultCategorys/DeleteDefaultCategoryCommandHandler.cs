
namespace ExpenseAssistant.Application.Handlers.DefaultCategorys
{
    public class DeleteDefaultCategoryCommandHandler : IRequestHandler<DeleteDefaultCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public DeleteDefaultCategoryCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<bool> Handle(DeleteDefaultCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.GetRepository<DefaultCategory>()
                                              .FirstOrDefaultWithIncludesAsync (
                                                    predicate: x => x.Id == request.Id &&
                                                                  !x.DeletedTime.HasValue,
                                                    includes: null
                                              );
                if (category == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                if (await _unitOfWork.GetRepository<Transaction>().Entities.AnyAsync(_ => _.CategoryId == request.Id))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.CategoryHaveTransaction);
                }

                var userId = (_userContextService.GetUserId()).ToString();
                category.UpdateIsDeleted(true, userId);
                await _unitOfWork.GetRepository<DefaultCategory>().UpdateAsync(category);
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}
