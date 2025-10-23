
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class CreatePersonalCategoryCommandHandler : IRequestHandler<CreatePersonalCategoryCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        public CreatePersonalCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
        }

        public async Task<Guid> Handle(CreatePersonalCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var personalCategory = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);

                if (personalCategory.Any(c => c.Name == request.createPersonalCategoryRequest.Name))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);
                }

                var personalCategoryEntity = _mapper.Map<PersonalCategory>(request.createPersonalCategoryRequest);

                personalCategoryEntity.UserId = userId.Value;

                var parentCate = personalCategory.FirstOrDefault(c => c.Id == request.createPersonalCategoryRequest.ParentId);

                if (parentCate != null && !parentCate.UserId.HasValue)
                {
                    personalCategoryEntity.DefaultParentId = request.createPersonalCategoryRequest.ParentId;
                    personalCategoryEntity.ParentId = null;
                }

                await _unitOfWork.GetRepository<PersonalCategory>().InsertAsync(personalCategoryEntity);
                await _unitOfWork.SaveAsync();

                return personalCategoryEntity.Id;
            }
            catch
            {
                throw;
            }
        }
    }
}
