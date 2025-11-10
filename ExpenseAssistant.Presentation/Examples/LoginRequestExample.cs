
using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Presentation.Examples
{
    public class LoginRequestExample : IExamplesProvider<LoginRequest>
	{
		public LoginRequest GetExamples()
		{
			return new LoginRequest
			{
				Email = "minh.tran2@example.com",
				Password = "String@123",
				RememberMe = false
			};
		}
	}

}
