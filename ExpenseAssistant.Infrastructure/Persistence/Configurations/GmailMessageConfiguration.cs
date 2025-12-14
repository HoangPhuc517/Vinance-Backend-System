using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class GmailMessageConfiguration : IEntityTypeConfiguration<GmailMessage>
	{
		private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};

		public void Configure(EntityTypeBuilder<GmailMessage> builder)
		{
			builder.ToTable("GmailMessages");

			builder.HasKey(m => m.Id);

			builder.Property(m => m.messageId)
				.IsRequired()
				.HasMaxLength(255);

			builder.Property(m => m.Subject)
				.IsRequired()
				.HasMaxLength(500);

			builder.Property(m => m.From)
				.IsRequired()
				.HasMaxLength(255);

			builder.Property(m => m.Snippet)
				.IsRequired()
				.HasMaxLength(1000);

			builder.Property(m => m.TransactionDate)
				.IsRequired();

			builder.Property(m => m.Amount)
				.HasColumnType("decimal(18,2)");

			builder.Property(m => m.Note)
				.HasMaxLength(1000);

			builder.Property(m => m.GmailId)
				.IsRequired();

			builder.HasOne(m => m.Gmail)
				.WithMany(g => g.GmailMessages)
				.HasForeignKey(m => m.GmailId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.HasIndex(m => m.Subject);
			builder.HasIndex(m => m.From);
			builder.HasIndex(m => m.TransactionDate);
			builder.HasIndex(m => m.GmailId);
			builder.HasIndex(m => new { m.GmailId, m.messageId }).IsUnique();
		}	
	}
}
