namespace E_Commerce.Infrastructure
{
    public class SystemUserConfiguration : IEntityTypeConfiguration<SystemUsers>
    {
        public void Configure(EntityTypeBuilder<SystemUsers> builder)
        {
            builder.HasKey(e => e.UserId);
            builder.HasIndex(e => e.Email).IsUnique();
            builder.Property(e => e.Email).IsRequired().HasMaxLength(255);
            builder.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Street).IsRequired().HasMaxLength(200);
            builder.Property(e => e.City).IsRequired().HasMaxLength(100);
            builder.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);
        }
    }
}