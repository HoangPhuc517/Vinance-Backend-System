namespace ExpenseAssistant.Application.DTOs.Requests.UserDevice
{
    public class RegisterDeviceTokenRequest
    {
        public string DeviceToken { get; set; }
        public string? DeviceType { get; set; }
    }
}
