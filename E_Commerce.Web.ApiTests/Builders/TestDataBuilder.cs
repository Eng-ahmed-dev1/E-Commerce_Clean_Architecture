namespace E_Commerce.Web.ApiTests.Builders;

public static class TestDataBuilder
{
    private static readonly Random Random = new();

    public static ProductCreateViewModel ValidProduct(int? categoryId = null) => new()
    {
        Name = $"Phone-{Guid.NewGuid():N}"[..12],
        Description = "High-end phone",
        SKU = $"SKU-{Guid.NewGuid():N}"[..12],
        Price = 99 + Random.Next(1, 200),
        StockQuantity = Random.Next(1, 100),
        CategoryId = categoryId ?? 1,
        IsActive = true,
        IsFeatured = false
    };

    public static CategoryCreateViewModel ValidCategory() => new()
    {
        Name = $"Category-{Guid.NewGuid():N}"[..12],
        Description = "Generated category",
        ImageUrl = "https://example.com/img.png",
        IsActive = true
    };

    public static RegisterViewModel ValidRegister() => new()
    {
        FullName = "Test User",
        UserName = $"user_{Guid.NewGuid():N}"[..10],
        Email = $"u{Guid.NewGuid():N}@test.local",
        Password = "P@ssword1",
        ConfirmPassword = "P@ssword1",
        PhoneNumber = "01000000000",
        Street = "Main Street",
        City = "Cairo",
        PostalCode = "12345",
        DateOfBirth = new DateTime(2000, 1, 1),
        Country = CountryType.Egypt,
        Gender = GenderType.Male
    };

    public static OrderCreateViewModel ValidOrder(int userId, int productId) => new()
    {
        UserId = userId,
        PaymentMethod = "Card",
        ShippingStreet = "1 API Street",
        ShippingCity = "Cairo",
        ShippingState = "Cairo",
        ShippingCountry = "Egypt",
        ShippingCost = 10,
        Tax = 5,
        Discount = 0,
        Status = OrderStatus.Pending,
        PaymentStatus = PaymentStatusType.Pending,
        OrderItems = [new OrderItemCreateViewModel { ProductId = productId, Quantity = 1 }]
    };

    public static PaymentCreateViewModel ValidPayment(int orderId) => new()
    {
        OrderId = orderId,
        PaymentMethod = "Card",
        Amount = 100,
        Status = PaymentStatusType.Pending,
        TransactionId = $"TX-{Guid.NewGuid():N}"[..12]
    };
}
