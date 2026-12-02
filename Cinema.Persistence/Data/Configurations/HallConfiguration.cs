namespace Cinema.Persistence.Data.Configurations
{
    internal class HallConfiguration : IEntityTypeConfiguration<Hall>
    {
        public void Configure(EntityTypeBuilder<Hall> builder)
        {
            builder.Property(e => e.Name).HasMaxLength(50);
            builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(15);
        }
    }
}