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
                var duplicateCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .AsNoTracking()
                    .AnyAsync(c => c.Name == request.createDefaultCategoryRequest.Name 
                                && c.DeletedTime.HasValue,
                                cancellationToken);

                if (duplicateCategory) throw new BaseException(StatusCodes.Status400BadRequest, "Tên danh mục đã tồn tại");

                var defaultCategory = _mapper.Map<DefaultCategory>(request.createDefaultCategoryRequest);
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
