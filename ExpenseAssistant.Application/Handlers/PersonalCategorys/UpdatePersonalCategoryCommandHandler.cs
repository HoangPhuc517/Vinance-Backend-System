using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class UpdatePersonalCategoryCommandHandler : IRequestHandler<UpdatePersonalCategoryCommand, CategoryLookupResponse>
    {
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePersonalCategoryCommandHandler(IUnitOfWork unitOfWork, ICategoryUtil categoryLookupService, IUserContextService userContextService)
        {
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryLookupResponse> Handle(UpdatePersonalCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null) throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var category = await _unitOfWork.GetRepository<PersonalCategory>()
                                                .FirstOrDefaultWithIncludesAsync(
                                                    predicate: c => c.Id == request.Id
                                                                 && c.UserId == userId
                                                                 && !c.DeletedTime.HasValue,
                                                    includes: null);

                if (category == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var isDuplicateName = await _unitOfWork.GetRepository<PersonalCategory>()
                                                       .FirstOrDefaultWithIncludesAsync(
                                                                   c => c.Id != request.Id
                                                                     && c.UserId == userId
                                                                     && c.Name.ToLower() == request.Request.Name.ToLower()
                                                                     && !c.DeletedTime.HasValue);

                if (isDuplicateName != null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);

                category.Name = request.Request.Name;
                category.Icon = request.Request.Icon;
                category.Type = request.Request.Type.ToString();
                category.ParentId = request.Request.ParentId;
                category.UpdateModifiedProperties(null, userId.ToString());

                await _unitOfWork.GetRepository<PersonalCategory>().UpdateAsync(category);
                await _unitOfWork.SaveAsync();

                var result = await _categoryLookupService.GetCategoryAsync(category.Id);

                return result;
            }
            catch
            {
                throw;
            }
        }
    }
}
