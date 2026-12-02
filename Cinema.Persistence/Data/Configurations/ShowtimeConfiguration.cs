namespace Cinema.Persistence.Data.Configurations
{
    internal class ShowtimeConfiguration : IEntityTypeConfiguration<Showtime>
    {
        public void Configure(EntityTypeBuilder<Showtime> builder)
        {
            builder.HasOne(e => e.Movie).WithMany(movie => movie.Showtimes);
            builder.HasOne(e => e.Hall).WithMany(hall => hall.Showtimes);
            builder.Property(e => e.Price).HasColumnType("decimal(5,2)");
        }
    }
}