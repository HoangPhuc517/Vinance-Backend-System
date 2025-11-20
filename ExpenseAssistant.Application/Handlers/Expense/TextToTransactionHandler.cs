namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class TextToTransactionHandler : IRequestHandler<TextToTransactionCommand, string>
    {

        private readonly IGeminiService _geminiService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public TextToTransactionHandler(IGeminiService geminiService, IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _geminiService = geminiService;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(TextToTransactionCommand request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();

            var categoriesResult = new List<CategoryDefine>();

            var defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .Where(c => !c.ParentId.HasValue)
                .ToListAsync(cancellationToken);

            var personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
                .Entities
                .Where(c => !c.ParentId.HasValue && c.UserId == userId)
                .ToListAsync(cancellationToken);


            categoriesResult.AddRange(defaultCategories.Select(c =>
                new CategoryDefine { Id = c.Id, Name = c.Name }));

            categoriesResult.AddRange(personalCategories.Select(c =>
                new CategoryDefine { Id = c.Id, Name = c.Name }));


            return await _geminiService.ClassifyExpensesAsync(request.data.Promp, request.data.EmotionAI.ToString(), categoriesResult);
        }
    }
}
