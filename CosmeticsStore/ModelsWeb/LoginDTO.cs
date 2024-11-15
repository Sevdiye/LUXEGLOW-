using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsWeb
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Please input your email address.")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Please input your password.")]       
        public string Password { get; set; }
    }
}
