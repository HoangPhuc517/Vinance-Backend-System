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
                var param = request.createPersonalCategoryRequest;

                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var personalCategory = await _categoryLookupService.GetCategoriesByUserIdAsync(userId)
                                     ?? Enumerable.Empty<CategoryLookupResponse>();

                if (personalCategory.Any(c => c.Name == param.Name))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);
                }

                if (personalCategory.Any(c => c.Name == param.Name))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);
                }

                var personalCategoryEntity = _mapper.Map<PersonalCategory>(param);

                personalCategoryEntity.UserId = userId.Value;

                if (param.ParentId != null)
                {
                    var parentCate = personalCategory.FirstOrDefault(c => c.Id == param.ParentId);

                    if (parentCate == null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryNotFound);
                    }

                    if (parentCate.ParentId.HasValue || parentCate.DefaultParentId.HasValue)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryIsChild);
                    }

                    if (parentCate.IsPersonal)
                    {
                        personalCategoryEntity.ParentId = param.ParentId;
                        personalCategoryEntity.DefaultParentId = null;
                    }
                    personalCategoryEntity.DefaultParentId = param.ParentId;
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
