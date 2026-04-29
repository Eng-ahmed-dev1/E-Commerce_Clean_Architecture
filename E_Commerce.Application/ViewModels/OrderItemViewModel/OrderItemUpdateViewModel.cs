namespace E_Commerce.Application
{
    public class OrderItemUpdateViewModel
    {
        [Required]
        public int OrderItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
