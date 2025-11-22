namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class ReportBuilder
	{
		private readonly Report _report;

		public ReportBuilder()
		{
			_report = new Report
			{
				Title = "Test Report",
				Content = "Test Content"
            };
		}

		public ReportBuilder WithUserId(Guid userId)
		{
			_report.UserId = userId;
			return this;
		}

		public ReportBuilder WithReportTypeId(Guid reportTypeId)
		{
			_report.ReportTypeId = reportTypeId;
			return this;
		}	

		public ReportBuilder WithTitle(string title)
		{
			_report.Title = title;
			return this;
		}

		public ReportBuilder WithContent(string content)
		{
			_report.Content = content;
			return this;
		}

		public ReportBuilder WithAttachment(string attachment)
		{
			_report.Attachment = attachment;
			return this;
		}

		public ReportBuilder WithReply(string reply)
		{
			_report.Reply = reply;
			return this;
		}

		public ReportBuilder WithReplyDate(DateTimeOffset? replyDate)
		{
			_report.ReplyDate = replyDate;
			return this;
		}

		public ReportBuilder WithStatus(string status)
		{
			_report.Status = status;
			return this;
		}

		public Report Build() => _report;
	}
}

