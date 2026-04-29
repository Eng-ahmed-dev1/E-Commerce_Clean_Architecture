namespace E_Commerce.Infrastructure
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasOne(c => c.User)
                               .WithOne(u => u.Cart)
                               .HasForeignKey<Cart>(c => c.UserId)
                               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
