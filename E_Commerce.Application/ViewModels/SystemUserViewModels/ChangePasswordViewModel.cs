namespace E_Commerce.Application
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "The Old Password Field is required"), MaxLength(255), DataType(DataType.Password)]
        public string CurrentPassword { get; set; }


        [Required(ErrorMessage = "The Current Password Field is required"),
         DataType(DataType.Password), MaxLength(255)]
        public string NewPassword { get; set; }


        [Required(ErrorMessage = "The Confirmed Password Field is required"),
        DataType(DataType.Password), MaxLength(255),
        Compare(nameof(NewPassword), ErrorMessage = "The Confirm Password Must Be Match The Current Password")]
        public string ConfirmNewPassword { get; set; }

    }
}
