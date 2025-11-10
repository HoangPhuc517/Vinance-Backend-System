namespace ExpenseAssistant.Application.DTOs.Requests.Advertise
{
    public class ChangeStatusAdvertiseRequest
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
