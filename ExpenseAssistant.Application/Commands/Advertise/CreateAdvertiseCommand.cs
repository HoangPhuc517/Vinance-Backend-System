namespace ExpenseAssistant.Application.Commands.Advertise
{
    public class CreateAdvertiseCommand(CreateAdvertiseRequest advertiseRequest) : IRequest<Guid>
    {
        public CreateAdvertiseRequest AdvertiseRequest => advertiseRequest;
    }
}
