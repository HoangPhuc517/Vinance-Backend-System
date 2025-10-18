namespace ExpenseAssistant.Application.Commands.DefaultCategory
{
    public class UpdateDefaultCategoryCommand : IRequest<CategoryLookupResponse>
    {
        public Guid Id { get; set; }
        public UpdateCategoryRequest updateDefaultCategoryRequest;
        public UpdateDefaultCategoryCommand(Guid id, UpdateCategoryRequest updateDefaultCategoryRequest)
        {
            Id = id;
            this.updateDefaultCategoryRequest = updateDefaultCategoryRequest;
        }
    }
}
