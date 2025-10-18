namespace ExpenseAssistant.Application.Commands.PersonalCategory
{
    public class DeletePersonalCategoryCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public DeletePersonalCategoryCommand(Guid id)
        {
            Id = id;
        }
    }
}
