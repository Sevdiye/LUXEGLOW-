using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsWeb
{
    public class UpdateAccountDTO
    {
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string EmailAddress { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be  10 digits")]
        public string PhoneNumber { get; set; }

        [MinLength(10, ErrorMessage = "Address should be at least 10 characters long")]
        [MaxLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        [RegularExpression(@"^[\w\s,.-]+$", ErrorMessage = "Address can contain only letters, numbers and commas")]
        public string Address { get; set; }

    }
}
