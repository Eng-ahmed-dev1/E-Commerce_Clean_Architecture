namespace E_Commerce.Infrastructure
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasOne(p => p.Order)
                               .WithOne(o => o.Payment)
                               .HasForeignKey<Payment>(p => p.OrderId)
                               .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
