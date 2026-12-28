namespace Cinema.Persistence.Data.Configurations
{
    internal class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.Property(e => e.Comment).HasMaxLength(500);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.HasOne(e => e.User).WithMany(user => user.Reviews);
            builder.HasOne(e => e.Movie).WithMany(movie => movie.Reviews);
            builder.HasIndex(e => new { e.UserId, e.MovieId }).IsUnique();
            builder.HasIndex(e => new { e.MovieId, e.Rating, e.CreatedAt });
        }
    }
}