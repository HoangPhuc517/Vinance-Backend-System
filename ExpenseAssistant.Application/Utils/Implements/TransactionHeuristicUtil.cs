using ExpenseAssistant.Application.Utils.Interface;
using System.Text.RegularExpressions;

namespace ExpenseAssistant.Application.Utils.Implements
{
	public class TransactionHeuristicUtil : ITransactionHeuristicUtil
	{
		private static readonly Regex AmountRegex = new Regex(
			@"\b\d{1,3}(?:[.,]\d{3})+(?:[.,]\d+)?\b|\b\d{5,}\b",
			RegexOptions.IgnoreCase | RegexOptions.Compiled);

		private static readonly string[] Keywords =
		{
			"hóa đơn", "hoá đơn", "biên lai", "giao dịch", "thanh toán",
			"đơn hàng", "order", "invoice", "receipt", "payment", "paid",
			"successful", "success", "xác nhận", "confirm", "confirmation",
			"vé", "ticket", "booking", "tổng tiền", "tổng cộng"
		};

		public bool LooksLikeTransaction(string subject, string snippet, string bodyText)
		{
			var text = $"{subject} {snippet} {bodyText}".ToLowerInvariant();

			if (Keywords.Any(k => text.Contains(k)))
			{
				return true;
			}

			if (AmountRegex.IsMatch(text))
			{
				return true;
			}

			if (Regex.IsMatch(text, @"(đơn hàng|order)\s*[#:]?\s*[A-Za-z0-9\-]{4,}", RegexOptions.IgnoreCase))
			{
				return true;
			}

			return false;
		}
	}
}

