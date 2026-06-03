using RPT1.Models;
using System.ComponentModel.DataAnnotations;

namespace RPT1.Dtos
{
    public class ProjectAddDto
    {
        [Required]
        public string PrName { get; set; } = null!;

        [Required]
        public string PrDescription { get; set; } = null!;

        [Required]
        public DateTime? PrCDttm { get; set; }

        [Required]
        public string PrStatus { get; set; } = null!;

    }
}
