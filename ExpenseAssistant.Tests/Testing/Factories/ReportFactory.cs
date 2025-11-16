
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class ReportFactory
	{
		public static Report CreateDefault(User user, ReportType reportType)
		{
			return new ReportBuilder()
				.WithUser(user)
				.WithReportType(reportType)
				.WithTitle("Test Report")
				.WithContent("Test Content")
				.Build();
		}

		public static Report CreatePending(User user, ReportType reportType, string? title = null)
		{
			return new ReportBuilder()
				.WithUser(user)
				.WithReportType(reportType)
				.WithTitle(title ?? "Pending Report")
				.WithContent("Pending Content")
				.WithStatus("Pending")
				.Build();
		}

		public static Report CreateInProgress(User user, ReportType reportType, string? title = null)
		{
			return new ReportBuilder()
				.WithUser(user)
				.WithReportType(reportType)
				.WithTitle(title ?? "In Progress Report")
				.WithContent("In Progress Content")
				.WithStatus("InProgress")
				.Build();
		}

		public static Report CreateResolved(User user, ReportType reportType, string reply, string? title = null)
		{
			return new ReportBuilder()
				.WithUser(user)
				.WithReportType(reportType)
				.WithTitle(title ?? "Resolved Report")
				.WithContent("Resolved Content")
				.WithStatus("Resolved")
				.WithReply(reply)
				.WithReplyDate(DateTimeOffset.UtcNow)
				.Build();
		}

		public static Report CreateWithAttachment(User user, ReportType reportType, string attachment)
		{
			return new ReportBuilder()
				.WithUser(user)
				.WithReportType(reportType)
				.WithTitle("Report with Attachment")
				.WithContent("Content with attachment")
				.WithAttachment(attachment)
				.Build();
		}

		public static List<Report> CreateMany(User user, ReportType reportType, int count)
		{
			var reports = new List<Report>();
			for (int i = 0; i < count; i++)
			{
				reports.Add(new ReportBuilder()
					.WithUser(user)
					.WithReportType(reportType)
					.WithTitle($"Report {i}")
					.WithContent($"Content {i}")
					.WithStatus(i % 3 == 0 ? "Pending" : i % 3 == 1 ? "InProgress" : "Resolved")
					.Build());
			}
			return reports;
		}
	}
}

