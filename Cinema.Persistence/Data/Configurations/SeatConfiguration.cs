namespace Cinema.Persistence.Data.Configurations
{
    internal class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.Property(e => e.RowLabel).HasMaxLength(15);
            builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(15);
            builder.HasOne(e => e.Hall).WithMany(hall => hall.Seats);
            builder.HasIndex(e => new { e.HallId, e.RowLabel, e.SeatNumber }).IsUnique();
        }
    }
}