namespace ExpenseAssistant.Domain.Stores
{
	public static class ErrorCode
	{
		// User / Authentication
		public const int USER_NOT_FOUND = 1001;
		public const int INVALID_CREDENTIALS = 1002;
		public const int USER_LOCKED_OUT = 1003;
		public const int EMAIL_ALREADY_EXISTS = 1004;
		public const int PASSWORD_TOO_WEAK = 1005;
		public const int WRONG_EMAIL = 1006;
		public const int WRONG_PASSWORD = 1007;
		public const int USER_CREATION_FAILED = 1008;
		public const int EMAIL_ALREADY_CONFIRMED = 1009;
		public const int EMAIL_CONFIRMATION_FAILED = 1010;
		public const int EMAIL_SEND_FAILED = 1011;
		public const int INTERNAL_SERVER_ERROR = 9999;

		// Payment
		public const int ErrorCodePaymentFailed = 2001;
		public const int ErrorCodeInsufficientBalance = 2002;
	}
}
