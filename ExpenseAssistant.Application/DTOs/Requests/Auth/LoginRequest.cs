namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Required")]
        public string Password { get; set; }
        public bool RememberMe { get; set; } = false;
    }
}
