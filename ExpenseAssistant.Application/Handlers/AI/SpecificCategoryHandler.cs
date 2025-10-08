using ExpenseAssistant.Application.Commands.AI;

namespace ExpenseAssistant.Application.Handlers.AI
{
	public class SpecificCategoryHandler : IRequestHandler<SpecificCategoryCommand, string>
	{
		private readonly IGeminiService _geminiService;
		public SpecificCategoryHandler(IGeminiService geminiService)
		{
			_geminiService = geminiService;
		}
		public async Task<string> Handle(SpecificCategoryCommand request, CancellationToken cancellationToken)
		{
			return await _geminiService.ClassifyExpensesAsync(request.Prompt); 
		}
	}
}
