using ExpenseAssistant.Domain.Enums.Report;

namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class ReportBuilder
	{
		private readonly Report _report;

		public ReportBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_report = new Report
			{
				Id = Guid.NewGuid(),
				Title = "Test Report",
				Content = "Test Content",
				Attachment = null,
				Reply = null,
				ReplyDate = null,
				Status = ReportStatus.Pending.ToString(),
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public ReportBuilder WithId(Guid id)
		{
			_report.Id = id;
			return this;
		}

		public ReportBuilder WithUserId(Guid userId)
		{
			_report.UserId = userId;
			return this;
		}

		public ReportBuilder WithUser(User user)
		{
			_report.UserId = user.Id;
			_report.User = user;
			return this;
		}

		public ReportBuilder WithReportTypeId(Guid reportTypeId)
		{
			_report.ReportTypeId = reportTypeId;
			return this;
		}

		public ReportBuilder WithReportType(ReportType reportType)
		{
			_report.ReportTypeId = reportType.Id;
			_report.ReportType = reportType;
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

		public ReportBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_report.CreatedTime = createdTime;
			_report.LastUpdatedTime = createdTime;
			return this;
		}

		public Report Build() => _report;
	}
}

