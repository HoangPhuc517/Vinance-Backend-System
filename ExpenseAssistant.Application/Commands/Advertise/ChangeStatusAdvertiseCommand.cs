namespace ExpenseAssistant.Application.Commands.Advertise
{
    public class ChangeStatusAdvertiseCommand(ChangeStatusAdvertiseRequest changeStatusAdvertiseRequest) : IRequest<bool>
    {
        public ChangeStatusAdvertiseRequest ChangeStatusAdvertise => changeStatusAdvertiseRequest;
    }
}
