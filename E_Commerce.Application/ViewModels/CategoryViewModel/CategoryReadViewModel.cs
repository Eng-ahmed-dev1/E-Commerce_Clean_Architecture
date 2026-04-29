namespace E_Commerce.Application
{
    public class CategoryReadViewModel
    {
        public int CategoryId { get; set; } // For Delete
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
