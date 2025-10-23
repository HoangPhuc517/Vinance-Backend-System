
using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Presentation.Examples
{
    public class LoginRequestExample : IExamplesProvider<LoginRequest>
	{
		public LoginRequest GetExamples()
		{
			return new LoginRequest
			{
				Email = "user@example.com",
				Password = "P@ssw0rd!",
				RememberMe = true
			};
		}
	}

}
