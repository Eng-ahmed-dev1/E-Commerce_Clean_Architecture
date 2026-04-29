namespace E_Commerce.Application
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapAuthentication();
            MapCartItem();
            MapCart();
            MapCategory();
            MapCoupon();
            MapOrder();
            OrderItem();
            MapProduct();
            MapPayment();
            ProductImage();
            MapReview();
            MapWishlist();
        }

        private void MapAuthentication()
        {
            CreateMap<RegisterViewModel, SystemUsers>()
                .ForMember(dest => dest.UserId, p => p.Ignore())
                .ForMember(dest => dest.Wishlists, p => p.Ignore())
                .ForMember(dest => dest.Reviews, p => p.Ignore())
                .ForMember(dest => dest.Orders, p => p.Ignore())
                .ForMember(dest => dest.Cart, p => p.Ignore())
                .ForMember(dest => dest.CreatedAt, p => p.Ignore());

            CreateMap<SystemUsers, LoginViewModel>();
        }

        private void MapCart()
        {
            CreateMap<Cart, CartViewModel>()
                .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.Subtotal, opt => opt.Ignore())
                .ForMember(dest => dest.CouponCode, opt => opt.Ignore())
                .ForMember(dest => dest.Discount, opt => opt.Ignore())
                .ForMember(dest => dest.Total, opt => opt.Ignore())
                .ForMember(dest => dest.IsCouponApplied, opt => opt.Ignore())
                .ForMember(dest => dest.CouponMessage, opt => opt.Ignore());
        }

        private void MapCartItem()
        {
            CreateMap<CartItemCreateViewModel, CartItem>()
                .ForMember(dest => dest.CartItemId, opt => opt.Ignore())
                .ForMember(dest => dest.CartId, opt => opt.Ignore())
                .ForMember(dest => dest.AddedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            CreateMap<CartItemUpdateViewModel, CartItem>()
                .ForMember(dest => dest.ProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CartId, opt => opt.Ignore())
                .ForMember(dest => dest.AddedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            CreateMap<CartItem, CartItemReadViewModel>()
                .ForMember(dest => dest.ProductName, p => p.MapFrom(src => src.Product != null ? src.Product.Name : "N/A"))
                .ForMember(dest => dest.ProductImage, p => p.MapFrom(src =>
                    src.Product != null && src.Product.ProductImages != null && src.Product.ProductImages.Any()
                        ? src.Product.ProductImages.OrderBy(pi => pi.IsPrimary ? 0 : 1)
                            .ThenBy(pi => pi.DisplayOrder)
                            .Select(pi => pi.ImageUrl)
                            .FirstOrDefault()
                        : "/Images/no-image.jpg"))
                .ForMember(dest => dest.Price, p => p.MapFrom(src => src.Product != null ? src.Product.Price : 0))
                .ForMember(dest => dest.AvailableStock, p => p.MapFrom(src => src.Product != null ? src.Product.StockQuantity : 0))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src =>
                    src.Product != null && src.Product.Category != null
                        ? src.Product.Category.Name
                        : "Uncategorized"))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Price * src.Quantity : 0));
        }

        private void MapCategory()
        {
            CreateMap<CategoryCreateViewModel, Category>()
                .ForMember(dest => dest.CategoryId, p => p.Ignore())
                .ForMember(dest => dest.Products, p => p.Ignore());

            CreateMap<CategoryUpdateViewModel, Category>()
                .ForMember(dest => dest.Products, p => p.Ignore());

            CreateMap<Category, CategoryReadViewModel>();
        }

        private void MapCoupon()
        {
            CreateMap<CouponCreateViewModel, Coupon>()
                .ForMember(dest => dest.CouponId, opt => opt.Ignore())
                .ForMember(dest => dest.UsageCount, opt => opt.Ignore());

            CreateMap<CouponUpdateViewModel, Coupon>();
            CreateMap<Coupon, CouponReadViewModel>();
            CreateMap<Coupon, CouponUpdateViewModel>();
        }

        private void MapOrder()
        {
            CreateMap<OrderCreateViewModel, Order>()
                .ForMember(dest => dest.OrderItems, p => p.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest.OrderId, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore())
                .ForMember(dest => dest.Payment, p => p.Ignore())
                .ForMember(dest => dest.OrderNumber, p => p.Ignore())
                .ForMember(dest => dest.SubTotal, p => p.Ignore())
                .ForMember(dest => dest.OrderDate, p => p.Ignore())
                .ForMember(dest => dest.TotalAmount, p => p.Ignore())
                .ForMember(dest => dest.ShippedDate, p => p.Ignore())
                .ForMember(dest => dest.DeliveredDate, p => p.Ignore());

            CreateMap<OrderUpdateViewModel, Order>()
                .ForMember(dest => dest.OrderNumber, p => p.Ignore())
                .ForMember(dest => dest.UserId, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore())
                .ForMember(dest => dest.Payment, p => p.Ignore())
                .ForMember(dest => dest.SubTotal, p => p.Ignore())
                .ForMember(dest => dest.TotalAmount, p => p.Ignore())
                .ForMember(dest => dest.OrderItems, p => p.Ignore())
                .ForMember(dest => dest.OrderDate, p => p.Ignore());

            CreateMap<Order, OrderReadViewModel>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : "N/A"))
                .ForMember(dest => dest.UserEmail, p => p.MapFrom(src => src.User != null ? src.User.Email : "N/A"))
                .ForMember(dest => dest.TotalItems, p => p.MapFrom(src => src.OrderItems != null ? src.OrderItems.Count : 0))
                .ForMember(dest => dest.OrderItems, p => p.MapFrom(src => src.OrderItems));
        }

        private void OrderItem()
        {
            CreateMap<OrderItem, OrderItemReadViewModel>()
                .ForMember(dest => dest.SKU, p => p.MapFrom(src => src.Product != null ? src.Product.SKU : "N/A"))
                .ForMember(dest => dest.ProductName, p => p.MapFrom(src => src.Product != null ? src.Product.Name : "N/A"))
                .ForMember(dest => dest.UnitPrice, p => p.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Total, p => p.MapFrom(src => src.UnitPrice * src.Quantity));

            CreateMap<OrderItemUpdateViewModel, OrderItem>()
                .ForMember(dest => dest.OrderId, p => p.Ignore())
                .ForMember(dest => dest.ProductId, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore())
                .ForMember(dest => dest.Discount, p => p.Ignore())
                .ForMember(dest => dest.TotalPrice, p => p.Ignore())
                .ForMember(dest => dest.UnitPrice, p => p.Ignore())
                .ForMember(dest => dest.Order, p => p.Ignore());

            CreateMap<OrderItemCreateViewModel, OrderItem>()
                .ForMember(dest => dest.OrderItemId, p => p.Ignore())
                .ForMember(dest => dest.OrderId, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore())
                .ForMember(dest => dest.Discount, p => p.Ignore())
                .ForMember(dest => dest.TotalPrice, p => p.Ignore())
                .ForMember(dest => dest.UnitPrice, p => p.Ignore())
                .ForMember(dest => dest.Order, p => p.Ignore());
        }

        private void MapProduct()
        {
            CreateMap<ProductCreateViewModel, Product>()
                .ForMember(dest => dest.ProductId, p => p.Ignore())
                .ForMember(dest => dest.Rating, p => p.Ignore())
                .ForMember(dest => dest.ReviewCount, p => p.Ignore())
                .ForMember(dest => dest.CreatedAt, p => p.Ignore())
                .ForMember(dest => dest.UpdatedAt, p => p.Ignore())
                .ForMember(dest => dest.Category, p => p.Ignore())
                .ForMember(dest => dest.ProductImages, p => p.Ignore())
                .ForMember(dest => dest.Reviews, p => p.Ignore())
                .ForMember(dest => dest.CartItems, p => p.Ignore())
                .ForMember(dest => dest.OrderItems, p => p.Ignore())
                .ForMember(dest => dest.Wishlists, p => p.Ignore());

            CreateMap<ProductUpdateViewModel, Product>()
                .ForMember(dest => dest.Rating, p => p.Ignore())
                .ForMember(dest => dest.ReviewCount, p => p.Ignore())
                .ForMember(dest => dest.CreatedAt, p => p.Ignore())
                .ForMember(dest => dest.UpdatedAt, p => p.Ignore())
                .ForMember(dest => dest.Category, p => p.Ignore())
                .ForMember(dest => dest.ProductImages, p => p.Ignore())
                .ForMember(dest => dest.Reviews, p => p.Ignore())
                .ForMember(dest => dest.CartItems, p => p.Ignore())
                .ForMember(dest => dest.OrderItems, p => p.Ignore())
                .ForMember(dest => dest.Wishlists, p => p.Ignore());

            CreateMap<Product, ProductReadViewModel>()
                .ForMember(dest => dest.CategoryName, p => p.MapFrom(src => src.Category != null ? src.Category.Name : "N/A"))
                .ForMember(dest => dest.PrimaryImageUrl, p => p.MapFrom(src =>
                    src.ProductImages != null && src.ProductImages.Any()
                        ? src.ProductImages.OrderBy(pi => pi.IsPrimary ? 0 : 1)
                            .ThenBy(pi => pi.DisplayOrder)
                            .Select(pi => pi.ImageUrl)
                            .FirstOrDefault()
                        : "/Images/no-image.jpg"))
                .ForMember(dest => dest.ImageUrls, p => p.MapFrom(src =>
                    src.ProductImages != null && src.ProductImages.Any()
                        ? src.ProductImages.Select(img => img.ImageUrl).ToList()
                        : new List<string>()));
        }

        private void MapPayment()
        {
            CreateMap<PaymentCreateViewModel, Payment>()
                .ForMember(dest => dest.PaymentId, p => p.Ignore())
                .ForMember(dest => dest.Order, p => p.Ignore());

            CreateMap<PaymentUpdateViewModel, Payment>()
                .ForMember(dest => dest.PaymentId, p => p.Ignore())
                .ForMember(dest => dest.OrderId, p => p.Ignore())
                .ForMember(dest => dest.Amount, p => p.Ignore())
                .ForMember(dest => dest.PaymentDate, p => p.Ignore())
                .ForMember(dest => dest.Order, p => p.Ignore());

            CreateMap<Payment, PaymentReadViewModel>();
        }

        private void ProductImage()
        {
            CreateMap<ProductImageCreateViewModel, ProductImage>()
                .ForMember(dest => dest.ProductImageId, p => p.Ignore())
                .ForMember(dest => dest.ImageUrl, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore());

            CreateMap<ProductImageUpdateViewModel, ProductImage>()
                .ForMember(dest => dest.ProductId, p => p.Ignore())
                .ForMember(dest => dest.ImageUrl, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore());

            CreateMap<ProductImage, ProductImageReadViewModel>();
        }

        private void MapReview()
        {
            CreateMap<ReviewCreateViewModel, Review>()
                .ForMember(dest => dest.ReviewId, p => p.Ignore())
                .ForMember(dest => dest.UserId, p => p.Ignore())
                .ForMember(dest => dest.IsVerifiedPurchase, p => p.Ignore())
                .ForMember(dest => dest.CreatedAt, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore());

            CreateMap<ReviewUpdateViewModel, Review>()
                .ForMember(dest => dest.ProductId, p => p.Ignore())
                .ForMember(dest => dest.UserId, p => p.Ignore())
                .ForMember(dest => dest.IsVerifiedPurchase, p => p.Ignore())
                .ForMember(dest => dest.CreatedAt, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore());

            CreateMap<Review, ReviewReadViewModel>()
                .ForMember(dest => dest.UserName, p => p.MapFrom(src => src.User != null ? src.User.FullName : "Anonymous"));
        }

        private void MapWishlist()
        {
            CreateMap<WishlistCreateViewModel, Wishlist>()
                .ForMember(dest => dest.WishlistId, p => p.Ignore())
                .ForMember(dest => dest.UserId, p => p.Ignore())
                .ForMember(dest => dest.AddedAt, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore());

            CreateMap<WishlistUpdateViewModel, Wishlist>()
                .ForMember(dest => dest.WishlistId, p => p.Ignore())
                .ForMember(dest => dest.AddedAt, p => p.Ignore())
                .ForMember(dest => dest.User, p => p.Ignore())
                .ForMember(dest => dest.Product, p => p.Ignore());

            CreateMap<Wishlist, WishlistReadViewModel>()
                .ForMember(dest => dest.ProductName, p => p.MapFrom(src => src.Product != null ? src.Product.Name : "N/A"))
                .ForMember(dest => dest.ProductImageUrl, p => p.MapFrom(src =>
                    src.Product != null && src.Product.ProductImages != null && src.Product.ProductImages.Any()
                        ? src.Product.ProductImages.OrderBy(pi => pi.IsPrimary ? 0 : 1)
                            .ThenBy(pi => pi.DisplayOrder)
                            .Select(pi => pi.ImageUrl)
                            .FirstOrDefault()
                        : "/Images/no-image.jpg"))
                .ForMember(dest => dest.Price, p => p.MapFrom(src => src.Product != null ? src.Product.Price : 0))
                .ForMember(dest => dest.DiscountPrice, p => p.MapFrom(src => src.Product != null ? src.Product.DiscountPrice : null))
                .ForMember(dest => dest.IsInStock, p => p.MapFrom(src => src.Product != null && src.Product.StockQuantity > 0));
        }
    }
}