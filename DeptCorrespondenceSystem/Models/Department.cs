using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DeptCorrespondenceSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required, MaxLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? DepartmentCode { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        [JsonIgnore]

        public ICollection<InwardLetter>? InwardLetters { get; set; }
        [JsonIgnore]

        public ICollection<OutwardLetter>? OutwardLetters { get; set; }
    }
}
