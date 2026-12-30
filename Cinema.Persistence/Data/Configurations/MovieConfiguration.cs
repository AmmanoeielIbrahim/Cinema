namespace Cinema.Persistence.Data.Configurations
{
    internal class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(100);
            builder.Property(e => e.PosterUrl).HasMaxLength(300);
            builder.Property(e => e.PromoUrl).HasMaxLength(300);
            builder.HasIndex(e => e.Title).IsUnique();
            builder.HasIndex(e => e.IsActive);
        }
    }
}