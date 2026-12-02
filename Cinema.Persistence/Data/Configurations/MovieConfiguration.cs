namespace Cinema.Persistence.Data.Configurations
{
    internal class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(50);
            builder.Property(e => e.PosterUrl).HasMaxLength(100);
            builder.Property(e => e.PromoUrl).HasMaxLength(100);
        }
    }
}