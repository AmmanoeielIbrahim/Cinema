namespace Cinema.Persistence.Data.Configurations
{
    internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(15);
            builder.HasOne(e => e.User).WithMany(user => user.Bookings).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(e => new { e.Status, e.ExpiresAt });
            builder.HasIndex(e => new { e.CreatedAt, e.Status });
            builder.HasIndex(e => new { e.UserId, e.CreatedAt });
        }
    }
}