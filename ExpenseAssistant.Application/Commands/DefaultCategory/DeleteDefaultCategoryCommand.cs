namespace ExpenseAssistant.Application.Commands.DefaultCategory
{
    public class DeleteDefaultCategoryCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public DeleteDefaultCategoryCommand(Guid id)
        {
            Id = id;
        }
    }
}
