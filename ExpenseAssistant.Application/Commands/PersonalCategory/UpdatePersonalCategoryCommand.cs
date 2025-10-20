using ExpenseAssistant.Application.DTOs.Requests.Category;
using ExpenseAssistant.Application.DTOs.Responses.Category;

namespace ExpenseAssistant.Application.Commands.PersonalCategory
{
    public class UpdatePersonalCategoryCommand : IRequest<CategoryLookupResponse>
    {
        public Guid Id { get; set; }
        public UpdateCategoryRequest Request { get; set; }

        public UpdatePersonalCategoryCommand(Guid Id, UpdateCategoryRequest request)
        {
            this.Id = Id;
            this.Request = request;
        }
    }
}
