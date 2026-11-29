
// App #1 - Atlas TaskFlow

using System.ComponentModel.DataAnnotations;

namespace Atlas_TaskFlow_App.Models
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";


        [Required]
        [EmailAddress]
        [StringLength(256)]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = "";


        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";


        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(Password),
            ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";


        [Required]
        [Display(Name = "Account Type")]
        public string AccountType { get; set; } = "Member";


        [DataType(DataType.Password)]
        [StringLength(256)]
        [Display(Name = "Admin Invitation Code")]
        public string? AdminCode { get; set; }
    }
}
