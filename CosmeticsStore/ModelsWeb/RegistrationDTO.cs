using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsWeb
{
    public class RegistrationDTO
    {
        [Required(ErrorMessage = "Please input your first name")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First name can contain only letters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Please input your last name")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last name can contain only letters")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Please input email address")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Please input phone number")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be  10 digits")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please input password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Please input your address")]
        [MinLength(10, ErrorMessage = "Address should be at least 10 characters long")]
        [MaxLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        [RegularExpression(@"^[\w\s,.-]+$", ErrorMessage = "Address can contain only letters, numbers and commas")]
        public string Address { get; set; }
    }
}
