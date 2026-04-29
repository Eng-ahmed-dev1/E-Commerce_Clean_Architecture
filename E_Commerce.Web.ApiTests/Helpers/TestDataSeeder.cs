namespace E_Commerce.Web.ApiTests.Helpers;

public static class TestDataSeeder
{
    public static void Seed(AppDbContext db)
    {
        var category = new Category
        {
            CategoryId = 1,
            Name = "Electronics",
            Description = "Seed category",
            ImageUrl = "https://example.com/cat.png",
            IsActive = true
        };

        var product = new Product
        {
            ProductId = 1,
            CategoryId = 1,
            Name = "Seed Product",
            Description = "Seed product description",
            SKU = "SEED-SKU-001",
            Price = 100,
            StockQuantity = 10,
            IsActive = true
        };

        db.Categories.Add(category);
        db.Products.Add(product);
        db.SaveChanges();
    }
}
