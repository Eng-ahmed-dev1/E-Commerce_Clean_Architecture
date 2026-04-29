namespace E_Commerce.Domain
{
    public class SystemUsers : IdentityUser<int>
    {
        // Main Information 

        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; }

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; }

        [Phone, MaxLength(20)]
        public string PhoneNumber { get; set; }
        // DateTime Properties 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime DataOfBirth { get; set; }
        // Boolean Properties 
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public bool IsEmailVerified { get; set; } = false;
        //Address Properties
        [Required, MaxLength(200)]
        public string Street { get; set; }

        [Required, MaxLength(100)]
        public string City { get; set; }
        [Required, MaxLength(20)]
        public string PostalCode { get; set; }
        // Enums Properties 
        [Required, MaxLength(100)]
        public CountryType Country { get; set; }
        public GenderType Gender { get; set; }


        // Navigation Properties
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public virtual Cart Cart { get; set; }
        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new HashSet<Wishlist>();
    }
}