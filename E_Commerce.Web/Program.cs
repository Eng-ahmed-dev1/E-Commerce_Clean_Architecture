using System.Threading.Tasks;

namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add framework services.
            builder.Services.AddControllers();
            builder.Services.AddMemoryCache();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpContextAccessor();

            // Configure database.
            builder.Services.AddDbContext<AppDbContext>(x =>
                x.UseSqlServer(builder.Configuration.GetConnectionString("DevConn")));

            // Register repositories and application services.
            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<IPImageRepo, PImageRepo>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IOrderItemService, OrderItemService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<ICouponService, CouponService>();
            builder.Services.AddScoped<IProductImageService, ProductImageService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IWishlistService, WishlistService>();

            // Register AutoMapper profiles from application layer.
            builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

            // Configure Identity.
            builder.Services.AddIdentity<SystemUsers, IdentityRole<int>>(option =>
            {
                option.User.RequireUniqueEmail = true;

                option.Password.RequireUppercase = true;
                option.Password.RequireLowercase = true;
                option.Password.RequiredLength = 8;
                option.Password.RequireDigit = true;
                option.Password.RequiredUniqueChars = 1;
                option.Password.RequireNonAlphanumeric = true;

                option.Lockout.AllowedForNewUsers = true;
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                option.Lockout.MaxFailedAccessAttempts = 5;
            }).AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });

            builder.Services.ConfigureApplicationCookie(option =>
            {
                option.AccessDeniedPath = "/api/account/access-denied";
                option.LoginPath = "/api/account/login";
                option.Cookie.IsEssential = true;
                option.Cookie.HttpOnly = true;
                option.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            });

            var app = builder.Build();

            // Configure middleware pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<AppDbContext>();
                    var userManager = services.GetRequiredService<UserManager<SystemUsers>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

                    // Apply migrations only for relational providers.
                    if (context.Database.IsRelational())
                    {
                        await context.Database.MigrateAsync();
                    }

                    // Seed data
                  await SeedInitialData.SeedDataAsync(context, userManager, roleManager);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapGet("/", () =>
                app.Environment.IsDevelopment()
                    ? Results.Redirect("/swagger")
                    : Results.Ok(new { message = "E_Commerce API is running" }));

            app.MapControllers();

            app.Run();
        }
    }
}
