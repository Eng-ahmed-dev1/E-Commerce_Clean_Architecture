namespace E_Commerce.Infrastructure
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasOne(o => o.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.OrderNumber).IsUnique();
            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.OrderDate);
        }
    }
}
