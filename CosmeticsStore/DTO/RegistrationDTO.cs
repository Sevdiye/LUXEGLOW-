using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class RegistrationDTO
    {

        [Required(ErrorMessage = "Please input your first name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Please input your last name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Please input email address")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string EmailAddress { get; set; }
        [Required(ErrorMessage = "Please input phone number.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please input password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            ErrorMessage = "Password should be 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }



        [Required(ErrorMessage = "Please input your address name")]
        public string Address { get; set; }
    }
}
