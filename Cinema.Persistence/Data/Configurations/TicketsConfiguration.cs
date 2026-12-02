namespace Cinema.Persistence.Data.Configurations
{
    internal class TicketsConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasOne(e => e.Booking).WithMany(booking => booking.Tickets);
            builder.HasOne(e => e.Seat).WithMany(seat => seat.Tickets).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Showtime).WithMany(show => show.Tickets).OnDelete(DeleteBehavior.Restrict);
            builder.Property(e => e.Price).HasColumnType("decimal(6,2)");
            builder.HasIndex(e => new { e.ShowTimeId, e.SeatId }).IsUnique();
        }
    }
}