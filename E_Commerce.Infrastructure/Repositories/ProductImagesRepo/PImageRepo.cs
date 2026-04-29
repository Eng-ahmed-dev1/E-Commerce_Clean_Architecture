namespace E_Commerce.Infrastructure
{
    public class PImageRepo : IPImageRepo
    {
        private readonly AppDbContext _db;
        public PImageRepo(AppDbContext eCommerceDB)
        {
            _db = eCommerceDB;
        }
        public async Task AddImageAsync(ProductImage productImage)
        {
            await _db.ProductImages.AddAsync(productImage);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteImageAsync(ProductImage productImage)
        {
            _db.ProductImages.Remove(productImage);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateImageAsync(ProductImage productImage)
        {
            _db.ProductImages.Update(productImage);
            await _db.SaveChangesAsync();
        }
    }
}
