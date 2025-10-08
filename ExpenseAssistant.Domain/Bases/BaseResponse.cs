using System.Net;

namespace ExpenseAssistant.Domain.Bases
{
	public class BaseResponse<T>
	{
		public T? Result { get; set; }
		public bool Success { get; set; }
		public ErrorResponse? Error { get; set; }

		public BaseResponse() { }

		private BaseResponse(T? result, bool success, ErrorResponse? error)
		{
			Result = result;
			Success = success;
			Error = error;
		}

		// Success Response
		public static BaseResponse<T> Ok(T? data)
		{
			return new BaseResponse<T>(data, true, null);
		}
		
		// Fail Response
		public static BaseResponse<T> Fail(string message, int code = 400)
		{
			return new BaseResponse<T>(default, false, new ErrorResponse { Code = code, Message = message });
		}

		// Fail Response with data
		public static BaseResponse<T> Fail(string message, int code, T? data)
		{
			return new BaseResponse<T>(data, false, new ErrorResponse { Code = code, Message = message });
		}

	}

	public class ErrorResponse
	{
		public int Code { get; set; }
		public string Message { get; set; } = string.Empty;
	}
}
