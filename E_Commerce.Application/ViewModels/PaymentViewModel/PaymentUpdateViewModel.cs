namespace E_Commerce.Application
{
    public class PaymentUpdateViewModel
    {
        public int PaymentId { get; set; }
        [Required]
        public int OrderId { get; set; }

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; }
        [Required]
        public PaymentStatusType Status { get; set; }
    }
}
