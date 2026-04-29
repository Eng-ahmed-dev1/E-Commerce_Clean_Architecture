using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure
{
    public static class SeedInitialData
    {
        public static async Task SeedDataAsync(AppDbContext context, UserManager<SystemUsers> userManager, RoleManager<IdentityRole<int>> roleManager)
        {
            // ══════════════════════════════════════════════════════════
            // 1. Seed Roles
            // ══════════════════════════════════════════════════════════
            await SeedRolesAsync(roleManager);

            // ══════════════════════════════════════════════════════════
            // 2. Seed Users
            // ══════════════════════════════════════════════════════════
            await SeedUsersAsync(userManager);

            // ══════════════════════════════════════════════════════════
            // 3. Seed Categories
            // ══════════════════════════════════════════════════════════
            await SeedCategoriesAsync(context);

            // ══════════════════════════════════════════════════════════
            // 4. Seed Products
            // ══════════════════════════════════════════════════════════
            await SeedProductsAsync(context);

            // ══════════════════════════════════════════════════════════
            // 5. Seed Coupons
            // ══════════════════════════════════════════════════════════
            await SeedCouponsAsync(context);

            // Save all changes
            await context.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════════════
        // Seed Roles
        // ══════════════════════════════════════════════════════════
        private static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
        {
            string[] roles = { "Admin", "Customer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }
        }

        // ══════════════════════════════════════════════════════════
        // Seed Users
        // ══════════════════════════════════════════════════════════
        private static async Task SeedUsersAsync(UserManager<SystemUsers> userManager)
        {
            // Admin User
            if (await userManager.FindByEmailAsync("admin@ecommerce.com") == null)
            {
                var adminUser = new SystemUsers
                {
                    UserName = "admin@ecommerce.com",
                    Email = "admin@ecommerce.com",
                    EmailConfirmed = true,
                    PhoneNumber = "01000000000",
                    FullName = "Ahmed Alaa"
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Customer Users
            var customers = new[]
            {
                new { Email = "ahmed@test.com", FirstName = "Ahmed", LastName = "Mohamed", Phone = "01111111111" },
                new { Email = "sara@test.com", FirstName = "Sara", LastName = "Ali", Phone = "01222222222" },
                new { Email = "mohamed@test.com", FirstName = "Mohamed", LastName = "Hassan", Phone = "01333333333" }
            };

            foreach (var customer in customers)
            {
                if (await userManager.FindByEmailAsync(customer.Email) == null)
                {
                    var user = new SystemUsers
                    {
                        UserName = customer.Email,
                        Email = customer.Email,
                        EmailConfirmed = true,
                        PhoneNumber = customer.Phone,
                        FullName = $"{customer.FirstName} {customer.LastName}"
                    };

                    var result = await userManager.CreateAsync(user, "Customer@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Customer");
                    }
                }
            }
        }

        // ══════════════════════════════════════════════════════════
        // Seed Categories
        // ══════════════════════════════════════════════════════════
        private static async Task SeedCategoriesAsync(AppDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return; // Already seeded

            var categories = new List<Category>
            {
                new Category { Name = "Electronics", Description = "Electronic devices and accessories" },
                new Category { Name = "Clothing", Description = "Men and women clothing" },
                new Category { Name = "Books", Description = "Books and educational materials" },
                new Category { Name = "Home & Kitchen", Description = "Home appliances and kitchen tools" },
                new Category { Name = "Sports", Description = "Sports equipment and accessories" },
                new Category { Name = "Beauty", Description = "Beauty and personal care products" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════════════
        // Seed Products
        // ══════════════════════════════════════════════════════════
        private static async Task SeedProductsAsync(AppDbContext context)
        {
            if (await context.Products.AnyAsync())
                return; // Already seeded

            var electronics = await context.Categories.FirstAsync(c => c.Name == "Electronics");
            var clothing = await context.Categories.FirstAsync(c => c.Name == "Clothing");
            var books = await context.Categories.FirstAsync(c => c.Name == "Books");
            var homeKitchen = await context.Categories.FirstAsync(c => c.Name == "Home & Kitchen");
            var sports = await context.Categories.FirstAsync(c => c.Name == "Sports");
            var beauty = await context.Categories.FirstAsync(c => c.Name == "Beauty");

            var products = new List<Product>
            {
                // Electronics
                new Product
                {
                    Name = "iPhone 15 Pro",
                    Description = "Latest Apple iPhone with A17 Pro chip and titanium design",
                    SKU = "IPHONE15PRO-001",
                    Price = 45000,
                    DiscountPrice = 42000,
                    StockQuantity = 50,
                    CategoryId = electronics.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "Flagship Samsung phone with S Pen and 200MP camera",
                    SKU = "SAMSUNG-S24-001",
                    Price = 40000,
                    DiscountPrice = 38000,
                    StockQuantity = 40,
                    CategoryId = electronics.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "MacBook Pro 14",
                    Description = "Apple MacBook Pro with M3 chip, 16GB RAM, 512GB SSD",
                    SKU = "MACBOOK-PRO-001",
                    Price = 80000,
                    StockQuantity = 20,
                    CategoryId = electronics.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "AirPods Pro (2nd Gen)",
                    Description = "Active Noise Cancellation, Adaptive Audio, USB-C charging",
                    SKU = "AIRPODS-PRO-001",
                    Price = 9000,
                    DiscountPrice = 8500,
                    StockQuantity = 100,
                    CategoryId = electronics.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Sony PlayStation 5",
                    Description = "Next-gen gaming console with 4K gaming and ultra-fast SSD",
                    SKU = "PS5-001",
                    Price = 25000,
                    StockQuantity = 30,
                    CategoryId = electronics.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },

                // Clothing
                new Product
                {
                    Name = "Nike Air Max Shoes",
                    Description = "Comfortable running shoes with Air Max cushioning",
                    SKU = "NIKE-AIRMAX-001",
                    Price = 3500,
                    DiscountPrice = 2800,
                    StockQuantity = 60,
                    CategoryId = clothing.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Adidas T-Shirt",
                    Description = "Cotton sports t-shirt, multiple colors available",
                    SKU = "ADIDAS-TSHIRT-001",
                    Price = 450,
                    StockQuantity = 150,
                    CategoryId = clothing.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Levi's Jeans 501",
                    Description = "Classic straight fit jeans, original fit",
                    SKU = "LEVIS-501-001",
                    Price = 1800,
                    DiscountPrice = 1500,
                    StockQuantity = 80,
                    CategoryId = clothing.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },

                // Books
                new Product
                {
                    Name = "Clean Code by Robert Martin",
                    Description = "A handbook of agile software craftsmanship",
                    SKU = "BOOK-CLEANCODE-001",
                    Price = 650,
                    StockQuantity = 45,
                    CategoryId = books.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "The Pragmatic Programmer",
                    Description = "Your journey to mastery, 20th Anniversary Edition",
                    SKU = "BOOK-PRAGMATIC-001",
                    Price = 700,
                    StockQuantity = 35,
                    CategoryId = books.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },

                // Home & Kitchen
                new Product
                {
                    Name = "Tefal Air Fryer",
                    Description = "Healthy cooking with 99% less fat, 4.2L capacity",
                    SKU = "TEFAL-AIRFRYER-001",
                    Price = 4500,
                    DiscountPrice = 3800,
                    StockQuantity = 25,
                    CategoryId = homeKitchen.CategoryId,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Nespresso Coffee Machine",
                    Description = "Original line espresso machine with milk frother",
                    SKU = "NESPRESSO-001",
                    Price = 5500,
                    StockQuantity = 18,
                    CategoryId = homeKitchen.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },

                // Sports
                new Product
                {
                    Name = "Yoga Mat Premium",
                    Description = "Extra thick 10mm yoga mat with carrying strap",
                    SKU = "YOGA-MAT-001",
                    Price = 550,
                    DiscountPrice = 450,
                    StockQuantity = 70,
                    CategoryId = sports.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Dumbbell Set 20kg",
                    Description = "Adjustable dumbbell set with storage case",
                    SKU = "DUMBBELL-20KG-001",
                    Price = 2200,
                    StockQuantity = 30,
                    CategoryId = sports.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },

                // Beauty
                new Product
                {
                    Name = "L'Oréal Shampoo",
                    Description = "Repair and shine shampoo for damaged hair, 400ml",
                    SKU = "LOREAL-SHAMPOO-001",
                    Price = 280,
                    StockQuantity = 120,
                    CategoryId = beauty.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Nivea Face Cream",
                    Description = "Daily moisturizing face cream with SPF 15, 100ml",
                    SKU = "NIVEA-FACECREAM-001",
                    Price = 320,
                    DiscountPrice = 280,
                    StockQuantity = 90,
                    CategoryId = beauty.CategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════════════
        // Seed Coupons
        // ══════════════════════════════════════════════════════════
        private static async Task SeedCouponsAsync(AppDbContext context)
        {
            if (await context.Coupons.AnyAsync())
                return; // Already seeded

            var coupons = new List<Coupon>
       {
        new Coupon
        {
            Code = "WELCOME10",
            Description = "Welcome discount for new customers - 10% off",
            DiscountType = DiscountType.Percentage,
            DiscountValue = 10,
            MaximumDiscount = 500,
            MinimumPurchase = 1000,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(3),
            UsageLimit = 100,
            UsageCount = 0
        },
        new Coupon
        {
            Code = "SUMMER50",
            Description = "Summer sale - 50 EGP flat discount",
            DiscountType = DiscountType.Fixed,
            DiscountValue = 50,
            MinimumPurchase = 500,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(2),
            UsageLimit = 200,
            UsageCount = 0
        },
        new Coupon
        {
            Code = "MEGA20",
            Description = "Mega sale - 20% off on orders above 2000 EGP",
            DiscountType = DiscountType.Percentage,
            DiscountValue = 20,
            MaximumDiscount = 1000,
            MinimumPurchase = 2000,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(1),
            UsageLimit = 50,
            UsageCount = 0
        },
        new Coupon
        {
            Code = "FLAT100",
            Description = "100 EGP instant discount",
            DiscountType = DiscountType.Fixed,
            DiscountValue = 100,
            MinimumPurchase = 800,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(15),
            UsageLimit = 150,
            UsageCount = 0
        },
        new Coupon
        {
            Code = "VIP15",
            Description = "VIP customers exclusive - 15% off",
            DiscountType = DiscountType.Percentage,
            DiscountValue = 15,
            MaximumDiscount = 800,
            MinimumPurchase = 1500,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(6),
            UsageLimit = 30,
            UsageCount = 0
        }
    };

            await context.Coupons.AddRangeAsync(coupons);
            await context.SaveChangesAsync();
        }
    }
}
