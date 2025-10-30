using ExpenseAssistant.Application.DTOs.Requests.Category;

namespace ExpenseAssistant.Application.Commands.DefaultCategory
{
    public class CreateDefaultCategoryCommand : IRequest<Guid>
    {
        public CreateDefaultCategoryRequest createDefaultCategoryRequest { get; set; }
        public CreateDefaultCategoryCommand(CreateDefaultCategoryRequest createDefaultCategoryRequest)
        {
            this.createDefaultCategoryRequest = createDefaultCategoryRequest;
        }
    }
}
