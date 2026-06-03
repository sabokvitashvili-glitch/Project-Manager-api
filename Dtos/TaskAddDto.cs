using System.ComponentModel.DataAnnotations;

namespace RPT1.Dtos
{
    public class TaskAddDto
    {
        [Required]
        public string TskName { get; set; } = null!;
        
        public string? Comment { get; set; }
        [Required]
        public string TskStatus { get; set; } = null!;
    }
}
