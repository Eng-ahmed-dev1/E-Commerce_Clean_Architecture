namespace E_Commerce.Infrastructure
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.HasIndex(e => e.Code).IsUnique();
            builder.HasIndex(e => e.IsActive);
        }
    }
}
