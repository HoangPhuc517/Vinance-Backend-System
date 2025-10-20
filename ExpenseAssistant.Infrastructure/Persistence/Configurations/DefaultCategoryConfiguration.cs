namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class DefaultCategoryConfiguration : IEntityTypeConfiguration<DefaultCategory>
    {
        public void Configure(EntityTypeBuilder<DefaultCategory> builder)
        {
            builder.ToTable("DefaultCategories");

            builder.HasKey(dc => dc.Id);

            builder.Property(dc => dc.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(dc => dc.Type)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(dc => dc.Icon)
                .HasMaxLength(500);

            builder.HasOne(dc => dc.Parent)
                .WithMany(dc => dc.Children)
                .HasForeignKey(dc => dc.ParentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relationship with PersonalCategories (one-to-many)
            builder.HasMany(dc => dc.PersonalCategories)
                .WithOne(pc => pc.DefaultParent)
                .HasForeignKey(pc => pc.DefaultParentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(dc => dc.ParentId);
            builder.HasIndex(dc => dc.Type);
            builder.HasIndex(dc => dc.Name);
        }
    }
}
