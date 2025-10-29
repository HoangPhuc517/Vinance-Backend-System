using ExpenseAssistant.Infrastructure.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class BlogConfiguration : IEntityTypeConfiguration<Blog>
	{
		public void Configure(EntityTypeBuilder<Blog> builder)
		{
			builder.ToTable("Blogs");

			builder.HasKey(b => b.Id);

			builder.Property(b => b.Title)
				.IsRequired()
				.HasMaxLength(255);

			builder.Property(b => b.ContentJson)
			.IsRequired()
			.HasColumnType("jsonb")
			.HasConversion(
				v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
				v => JsonSerializer.Deserialize<JsonObject>(v, (JsonSerializerOptions)null),
				new ValueComparer<JsonObject>(
					(c1, c2) => c1.Equals(c2),
					c => c.GetHashCode(),
					c => JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(c, (JsonSerializerOptions)null), (JsonSerializerOptions)null)
				));

			builder.Property(b => b.ContentHtml)
				.IsRequired();

			builder.Property(b => b.IsPublished)
				.IsRequired()
				.HasDefaultValue(true);

			builder.Property(b => b.ThumbnailUrl)
				.IsRequired()
				.HasMaxLength(255);

			builder.HasOne(b => b.Category)
			   .WithMany(u => u.Blogs)
			   .HasForeignKey(b => b.CategoryId)
			   .OnDelete(DeleteBehavior.SetNull);

			builder.HasIndex(b => b.Title);
			builder.HasIndex(b => b.CreatedTime);
		}
	}
}
