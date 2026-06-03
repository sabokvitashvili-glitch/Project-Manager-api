using System.ComponentModel.DataAnnotations;

namespace RPT1.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="Email field is empty")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage ="Password field is empty")]
        public string Password { get; set; }

    }
}
