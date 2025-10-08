namespace ExpenseAssistant.Application.Commands.AI
{
	public class SpecificCategoryCommand : IRequest<string>
	{
		public string Prompt { get; set; }
		public SpecificCategoryCommand(string prompt)
		{
			Prompt = prompt;
		}
	}
}
