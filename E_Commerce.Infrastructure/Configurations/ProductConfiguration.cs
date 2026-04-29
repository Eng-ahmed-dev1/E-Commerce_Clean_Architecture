namespace E_Commerce.Infrastructure
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.SKU).IsUnique();
            builder.HasIndex(e => e.Name);
            builder.HasIndex(e => e.CategoryId);
        }
    }
}
