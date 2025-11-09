using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class UpdatePersonalCategoryCommandHandler : IRequestHandler<UpdatePersonalCategoryCommand, bool>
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

        public async Task<bool> Handle(UpdatePersonalCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.Request;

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
                                                                     && c.Name.ToLower() == param.Name.ToLower()
                                                                     && !c.DeletedTime.HasValue);

                if (isDuplicateName != null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);

                var personCateList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId.Value);

                if (   param.ParentId != category.ParentId 
                    && param.ParentId != category.DefaultParentId 
                    && param.ParentId != null   )
                {
                    if (category.Children.Any())
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.CannotUpdateDueToExistingChild);
                    }

                    var parentCate = personCateList.FirstOrDefault(c => c.Id == param.ParentId);

                    if (parentCate == null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryNotFound);
                    }
                    if (parentCate.DefaultParentId.HasValue || parentCate.ParentId.HasValue)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryIsChild);
                    }
                    if (parentCate.IsPersonal)
                    {
                        category.ParentId = param.ParentId;
                        category.DefaultParentId = null;
                    }
                    else
                    {
                        category.DefaultParentId = param.ParentId;
                        category.ParentId = null;
                    }
                }

                category.Name = param.Name;
                category.Icon = param.Icon;
                category.Type = param.Type.ToString();
                category.UpdateModifiedProperties(null, userId.ToString());

                await _unitOfWork.GetRepository<PersonalCategory>().UpdateAsync(category);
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
