namespace ExpenseAssistant.Application.Utils.Interface
{
	public interface ITransactionHeuristicUtil
	{
		Task<bool> LooksLikeTransaction(string subject, string snippet, string bodyText);
	}
}

