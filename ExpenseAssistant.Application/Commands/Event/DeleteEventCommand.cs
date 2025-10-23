namespace ExpenseAssistant.Application.Commands.Event
{
    public class DeleteEventCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public DeleteEventCommand(Guid id)
        {
            this.Id = id;
        }
    }
}
