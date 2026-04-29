namespace E_Commerce.Infrastructure
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(r => r.Product)
                               .WithMany(p => p.Reviews)
                               .HasForeignKey(r => r.ProductId)
                               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => new { e.ProductId, e.UserId });
        }
    }
}
