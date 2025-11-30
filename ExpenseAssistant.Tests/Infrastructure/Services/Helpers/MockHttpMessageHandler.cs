using System.Net;

namespace ExpenseAssistant.Tests.Infrastructure.Services.Helpers
{
	// Helper class to mock HttpClient responses
	public class MockHttpMessageHandler : HttpMessageHandler
	{
		private HttpResponseMessage? _response;

		public void SetupResponse(string content, HttpStatusCode statusCode = HttpStatusCode.OK)
		{
			_response = new HttpResponseMessage(statusCode)
			{
				Content = new StringContent(content, Encoding.UTF8, "application/json")
			};
		}

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return Task.FromResult(_response ?? new HttpResponseMessage(HttpStatusCode.OK));
		}
	}
}

