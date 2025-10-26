using ExpenseAssistant.Application.DTOs.Requests.Category;

namespace ExpenseAssistant.Application.Commands.PersonalCategory
{
    public class CreatePersonalCategoryCommand : IRequest<Guid>
    {
        public CreatePersonalCategoryRequest createPersonalCategoryRequest { get; set; }
        public CreatePersonalCategoryCommand(CreatePersonalCategoryRequest createPersonalCategoryRequest)
        {
            this.createPersonalCategoryRequest = createPersonalCategoryRequest;
        }
    }
}
