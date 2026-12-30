namespace Cinema.Persistence.Data.Configurations
{
    internal class ShowtimeConfiguration : IEntityTypeConfiguration<Showtime>
    {
        public void Configure(EntityTypeBuilder<Showtime> builder)
        {
            builder.HasOne(e => e.Movie).WithMany(movie => movie.Showtimes).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Hall).WithMany(hall => hall.Showtimes).OnDelete(DeleteBehavior.Restrict);
            builder.Property(e => e.Price).HasColumnType("decimal(5,2)");
            builder.HasIndex(e => new { e.HallId, e.StartTime }).IsUnique();
            builder.HasIndex(e => e.StartTime);
            builder.HasIndex(e => new { e.MovieId, e.StartTime });
        }
    }
}