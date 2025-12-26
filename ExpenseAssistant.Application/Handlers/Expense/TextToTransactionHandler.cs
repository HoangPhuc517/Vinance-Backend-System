using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class TextToTransactionHandler : IRequestHandler<TextToTransactionCommand, TextToTranResponse>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly HttpClient _httpClient;
		private readonly AiModuleOptions _aiModuleOptions;

		public TextToTransactionHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, HttpClient httpClient, IOptions<AiModuleOptions> aiModuleOptions)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_httpClient = httpClient;
			_aiModuleOptions = aiModuleOptions.Value;
		}
		public async Task<TextToTranResponse> Handle(TextToTransactionCommand request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();

			var categoriesResult = new List<CategoryDefine>();

			var defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
				.Entities
				.Where(c => !c.DeletedTime.HasValue && (c.Type == CategoryType.Income.ToString() 
				|| c.Type == CategoryType.Expense.ToString() || c.Type == CategoryType.Repay.ToString() || c.Type == CategoryType.Lend.ToString() || c.Type == CategoryType.Borrow.ToString() || c.Type == CategoryType.DebtCollection.ToString()))


				.ToListAsync(cancellationToken);

			var personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
				.Entities
				.Where(c => !c.DeletedTime.HasValue && c.UserId == userId)
				.ToListAsync(cancellationToken);


			categoriesResult.AddRange(defaultCategories.Select(c =>
				new CategoryDefine { Id = c.Id, Name = c.Name, Type = c.Type }));

			categoriesResult.AddRange(personalCategories.Select(c =>
				new CategoryDefine { Id = c.Id, Name = c.Name , Type = c.Type }));

			var url = _aiModuleOptions.VoiceUrl;

			var payload = new
			{
				prompt = request.data.Promp,
				categories = categoriesResult
			};

			var json = JsonSerializer.Serialize(payload);
			var response = await _httpClient.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
			var result = await response.Content.ReadAsStringAsync();

			var tokenResponse = JsonSerializer.Deserialize<TextToTranResponse>(result, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			return tokenResponse;
		}
	}
}
