using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]

        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; } = string.Empty;
    }
}
