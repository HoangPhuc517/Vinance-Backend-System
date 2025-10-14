namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.ToTable("Reports");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(r => r.Content)
                .IsRequired();

            builder.Property(r => r.Attachment)
                .HasColumnType("bytea"); 

            builder.Property(r => r.Reply)
                .HasMaxLength(500);

            builder.Property(r => r.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(r => r.User)
                .WithMany(r => r.Reports)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(r => r.ReportType)
                .WithMany(r => r.Reports)
                .HasForeignKey(r => r.ReportTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(r => r.UserId);
            builder.HasIndex(r => r.ReportTypeId);
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.CreatedTime);
        }
    }
}
