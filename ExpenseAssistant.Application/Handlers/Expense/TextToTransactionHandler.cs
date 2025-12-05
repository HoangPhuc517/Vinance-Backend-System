using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class TextToTransactionHandler : IRequestHandler<TextToTransactionCommand, string>
    {

        private readonly IGeminiService _geminiService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
		private readonly HttpClient _httpClient;
		public TextToTransactionHandler(IGeminiService geminiService, IUnitOfWork unitOfWork, IUserContextService userContextService, HttpClient httpClient)
        {
            _geminiService = geminiService;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
			_httpClient = httpClient;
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

            var url = "https://ocr-module-l1rn.onrender.com/classify-expense";

			var payload = new
			{
				prompt = request.data.Promp,
				emotion = request.data.EmotionAI.ToString(),
				categories = categoriesResult
			};

			var json = JsonSerializer.Serialize(payload);
			var response = await _httpClient.PostAsync(
	url,
	new StringContent(json, Encoding.UTF8, "application/json")
);
			var result = await response.Content.ReadAsStringAsync();
            return result;
        }
    }
}
