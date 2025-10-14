namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class PersonalCategoryConfiguration : IEntityTypeConfiguration<PersonalCategory>
    {
        public void Configure(EntityTypeBuilder<PersonalCategory> builder)
        {
            builder.ToTable("PersonalCategories");

            builder.HasKey(pc => pc.Id);

            builder.Property(pc => pc.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(pc => pc.Type)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(pc => pc.Icon)
                .HasMaxLength(500); 

            builder.HasOne(pc => pc.User)
                .WithMany(pc => pc.PersonalCategories)
                .HasForeignKey(pc => pc.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(pc => pc.Parent)
                .WithMany(pc => pc.Children)
                .HasForeignKey(pc => pc.ParentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(pc => pc.DefaultParent)
                .WithMany(pc => pc.PersonalCategories)
                .HasForeignKey(pc => pc.DefaultParentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(pc => pc.UserId);
            builder.HasIndex(pc => pc.ParentId);
            builder.HasIndex(pc => pc.DefaultParentId);
            builder.HasIndex(pc => pc.Type);
        }
    }
}
