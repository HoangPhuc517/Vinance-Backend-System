namespace ExpenseAssistant.Application.Utils.Interface
{
	public interface ITransactionHeuristicUtil
	{
		bool LooksLikeTransaction(string subject, string snippet, string bodyText);
	}
}

