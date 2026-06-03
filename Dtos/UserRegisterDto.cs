using System.ComponentModel.DataAnnotations;

namespace RPT1.Dtos
{
    public class UserRegisterDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        [StringLength(50),MinLength(2)]
        public string Password { get; set; }
    }
}
