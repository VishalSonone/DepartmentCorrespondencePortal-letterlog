using System.ComponentModel.DataAnnotations;

namespace DeptCorrespondenceSystem.Models
{
    public class LetterSequence
    {
        [Key]
        public int SequenceId { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public int Month { get; set; }

        [Required]
        public int Day { get; set; }

        [Required, MaxLength(20)]
        public string Type { get; set; } = string.Empty; // "Inward" / "Outward"

        [Required]
        public int LastNumber { get; set; }
    }
}
