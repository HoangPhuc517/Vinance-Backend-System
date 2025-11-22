
namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class DeletePersonalCategoryCommandHandler : IRequestHandler<DeletePersonalCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public DeletePersonalCategoryCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<bool> Handle(DeletePersonalCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();

                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var category = await _unitOfWork.GetRepository<PersonalCategory>()
                                              .Entities
                                              .FirstOrDefaultAsync(x => x.Id == request.Id &&
                                                                   x.UserId == userId &&
                                                                  !x.DeletedTime.HasValue,
                                                                  cancellationToken);
                if (category == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                if (await _unitOfWork.GetRepository<Transaction>().Entities.AnyAsync(_ => _.CategoryId == request.Id))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.CategoryHaveTransaction);
                }

                await _unitOfWork.GetRepository<PersonalCategory>().DeleteAsync(category.Id);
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
