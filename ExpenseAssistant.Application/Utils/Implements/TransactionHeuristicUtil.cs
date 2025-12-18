using ExpenseAssistant.Domain.Enums.ConfigSystem;
using System.Text.RegularExpressions;

namespace ExpenseAssistant.Application.Utils.Implements
{
	public class TransactionHeuristicUtil : ITransactionHeuristicUtil
	{
        private const string AmountRegexDefault = @"\b\d{1,3}(?:[.,]\d{3})+(?:[.,]\d+)?\b|\b\d{5,}\b";

        private const string OrderCodeRegexDefault = @"(đơn hàng|order)\s*[#:]?\s*[A-Za-z0-9\-]{4,}";

        private const string KeywordsDefault = "hóa đơn,biên lai,order,paid,xác nhận,confirm";

        private readonly IConfigSystemUtil _configSystemUtil;

        public TransactionHeuristicUtil(IConfigSystemUtil configSystemUtil)
        {
            _configSystemUtil = configSystemUtil;
        }

        public async Task<bool> LooksLikeTransaction(string subject, string snippet, string bodyText)
        {
            var amountRegexString = await _configSystemUtil.GetAsync<string>(
                ConfigKeyEnum.GmailAmountRegex.ToString(),
                AmountRegexDefault);

            var keywordsString = await _configSystemUtil.GetAsync<string>(
                ConfigKeyEnum.GmailKeywords.ToString(),
                KeywordsDefault);

            var orderCodeRegexString = await _configSystemUtil.GetAsync<string>(
                ConfigKeyEnum.GmailOrderCode.ToString(),
                OrderCodeRegexDefault);

            var text = $"{subject} {snippet} {bodyText}".ToLowerInvariant();

                var keywords = keywordsString!.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                                             .Select(k => k.ToLowerInvariant());

                if (keywords.Any(k => text.Contains(k)))
                {
                    return true;
                }

                if (Regex.IsMatch(text, amountRegexString!, RegexOptions.IgnoreCase))
                {
                    return true;
                }

                if (Regex.IsMatch(text, orderCodeRegexString!, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            return false;
        }
    }
}

