
namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class AdvertiseConfiguration : IEntityTypeConfiguration<Advertise>
    {
        public void Configure(EntityTypeBuilder<Advertise> builder)
        {
            builder.ToTable("Advertises");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.Description)
                .IsRequired();

            builder.Property(a => a.ImageUrl)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.RedirectUrl)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.StartDate)
                .IsRequired();

            builder.Property(a => a.EndDate)
                .IsRequired();

            builder.Property(a => a.Status)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.ClickCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.HasIndex(a => a.Title);
            builder.HasIndex(a => a.Description);
            builder.HasIndex(a => a.StartDate);
            builder.HasIndex(a => a.EndDate);
        }
    }
}
