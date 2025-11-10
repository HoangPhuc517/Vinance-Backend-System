namespace ExpenseAssistant.Application.Commands.Advertise
{
    public class UpdateAdvertiseCommand(Guid id, UpdateAdvertiseRequest advertiseRequest) : IRequest<bool>
    {
        public Guid Id => id;
        public UpdateAdvertiseRequest AdvertiseRequest => advertiseRequest;
    }
}
