namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class EventMemberConfiguration : IEntityTypeConfiguration<EventMember>
    {
        public void Configure(EntityTypeBuilder<EventMember> builder)
        {
            builder.ToTable("EventMembers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.JoinDate)
                .IsRequired();

            builder.HasOne(e => e.User)
                .WithMany(e => e.EventMembers)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Event)
                .WithMany(e => e.EventMembers)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.EventId);
        }
    }
}
