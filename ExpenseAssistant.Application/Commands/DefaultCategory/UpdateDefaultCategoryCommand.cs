using ExpenseAssistant.Application.DTOs.Requests.Category;
using ExpenseAssistant.Application.DTOs.Responses.Category;

namespace ExpenseAssistant.Application.Commands.DefaultCategory
{
    public class UpdateDefaultCategoryCommand : IRequest<CategoryLookupResponse>
    {
        public Guid Id { get; set; }
        public UpdateCategoryRequest updateDefaultCategoryRequest { get; set; }
        public UpdateDefaultCategoryCommand(Guid id, UpdateCategoryRequest updateDefaultCategoryRequest)
        {
            Id = id;
            this.updateDefaultCategoryRequest = updateDefaultCategoryRequest;
        }
    }
}
