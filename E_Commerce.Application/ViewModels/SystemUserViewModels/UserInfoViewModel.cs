namespace E_Commerce.Application
{
    public class UserInfoViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }
        public CountryType Country { get; set; }
        public GenderType Gender { get; set; }

        public ICollection<string> Roles = new HashSet<string>();
    }
}