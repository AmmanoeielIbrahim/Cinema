namespace Cinema.Persistence.Data.Configurations
{
    internal class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.Method).HasConversion<string>().HasMaxLength(15);
            builder.Property(e => e.Provider).HasConversion<string>().HasMaxLength(15);
            builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(15);
            builder.Property(e => e.Amount).HasColumnType("decimal(8,2)");
            builder.HasOne(e => e.Booking).WithMany(booking => booking.Payments).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(e => e.TransactionRef).IsUnique()
                .HasFilter("[TransactionRef] IS NOT NULL");
            builder.HasIndex(e => new { e.Status, e.PaidAt, e.CreatedAt });
        }
    }
}