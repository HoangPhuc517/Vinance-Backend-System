

namespace ExpenseAssistant.Tests.Testing.Utils
{
	public static class MockingHelper
	{

		public static Mock<T> CreateMock<T>() where T : class
		{
			return new Mock<T>();
		}

		public static Mock<T> CreateMock<T>(MockBehavior behavior) where T : class
		{
			return new Mock<T>(behavior);
		}

		public static Mock<T> SetupReturn<T, TResult>(
			this Mock<T> mock, Expression<Func<T, TResult>> expression,
			TResult value) where T : class
		{
			mock.Setup(expression).Returns(value);
			return mock;
		}

		public static Mock<T> SetupReturnAsync<T, TResult>(
			this Mock<T> mock, Expression<Func<T, Task<TResult>>> expression,
			TResult value) where T : class
		{
			mock.Setup(expression).ReturnsAsync(value);
			return mock;
		}

		public static Mock<T> SetupThrow<T, TResult>(
			this Mock<T> mock, Expression<Func<T, TResult>> expression,
			Exception exception) where T : class
		{
			mock.Setup(expression).Throws(exception);
			return mock;
		}

		public static void VerifyCalled<T>(
			this Mock<T> mock, Expression<Action<T>> expression,
			Times times) where T : class
		{
			mock.Verify(expression, times);
		}

		public static void VerifyCalled<T, TResult>(
			this Mock<T> mock, Expression<Func<T, TResult>> expression,
			Times times) where T : class
		{
			mock.Verify(expression, times);
		}
	}
}

