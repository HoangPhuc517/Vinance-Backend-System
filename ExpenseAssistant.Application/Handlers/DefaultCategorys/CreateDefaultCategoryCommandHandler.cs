namespace ExpenseAssistant.Application.Handlers.DefaultCategorys
{
    public class CreateDefaultCategoryCommandHandler : IRequestHandler<CreateDefaultCategoryCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateDefaultCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateDefaultCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.createDefaultCategoryRequest;

                var duplicateCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                                                         .Entities
                                                         .AsNoTracking()
                                                         .AnyAsync(c => c.Name == param.Name 
                                                                     && !c.DeletedTime.HasValue,
                                                                     cancellationToken);

                if (duplicateCategory) throw new BaseException(StatusCodes.Status400BadRequest, $"{ErrorMessages.ErrorMessageDuplicateCategoryName} {param.Name}");

                if (param.ParentId != null)
                {
                    var parentCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                                                          .Entities
                                                          .AsNoTracking()
                                                          .FirstOrDefaultAsync(c => c.Id == param.ParentId
                                                                                   && !c.DeletedTime.HasValue,
                                                                                   cancellationToken);
                    if (parentCategory == null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryNotFound);
                    }
                    if (parentCategory.ParentId != null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryIsChild);
                    }
                }

                var defaultCategory = _mapper.Map<DefaultCategory>(param);
                await _unitOfWork.GetRepository<DefaultCategory>().InsertAsync(defaultCategory);
                await _unitOfWork.SaveAsync();
                return defaultCategory.Id;
            }
            catch
            {
                throw;
            }
        }
    }
}
