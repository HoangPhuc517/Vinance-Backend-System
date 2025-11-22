namespace ExpenseAssistant.Tests.Testing.Factories
{
    public static class ReportFactory
    {
        public static Report CreateDefault(
            Guid? userId = null,
            Guid? reportTypeId = null,
            string? title = null,
            string? content = null)
        {
            return new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(reportTypeId ?? Guid.NewGuid())
                .WithTitle(title ?? "Test Report")
                .WithContent(content ?? "Content")
                .Build();
        }

        public static Report CreateWithAttachment(string attachment)
        {
            return new ReportBuilder()
                .WithAttachment(attachment)
                .Build();
        }

        public static List<Report> CreateMany(int count)
        {
            var list = new List<Report>();
            for (int i = 0; i < count; i++)
            {
                list.Add(new ReportBuilder()
                    .WithTitle($"Report_{i}")
                    .WithContent($"Content_{i}")
                    .Build());
            }
            return list;
        }

        public static Report CreatePending(Guid? userId = null, Guid? typeId = null)
        {
            return new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(typeId ?? Guid.NewGuid())
                .WithStatus(ReportStatus.Pending.ToString())
                .Build();
        }

        public static Report CreateApproved(Guid? userId = null, Guid? typeId = null)
        {
            return new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(typeId ?? Guid.NewGuid())
                .WithStatus(ReportStatus.Approved.ToString())
                .Build();
        }

        public static Report CreateRejected(Guid? userId = null, Guid? typeId = null)
        {
            return new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(typeId ?? Guid.NewGuid())
                .WithStatus(ReportStatus.Rejected.ToString())
                .Build();
        }

        public static Report CreateWithOldAttachment(
            string oldAttachment,
            Guid? userId = null,
            Guid? typeId = null)
        {
            return new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(typeId ?? Guid.NewGuid())
                .WithAttachment(oldAttachment)
                .WithStatus(ReportStatus.Pending.ToString())
                .Build();
        }

        public static Report CreateDeleted(Guid? userId = null, Guid? typeId = null)
        {
            var report = new ReportBuilder()
                .WithUserId(userId ?? Guid.NewGuid())
                .WithReportTypeId(typeId ?? Guid.NewGuid())
                .Build();

            report.DeletedTime = DateTimeOffset.UtcNow;
            return report;
        }

        public static Report CreateFromUser(Guid userId, bool pending = true)
        {
            return new ReportBuilder()
                .WithUserId(userId)
                .WithStatus(pending ? ReportStatus.Pending.ToString() : ReportStatus.Approved.ToString())
                .Build();
        }
    }
}

