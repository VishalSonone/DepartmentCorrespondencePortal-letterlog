using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptCorrespondenceSystem.Models
{
    public class StaffUpload
    {
        [Key]
        public int UploadId { get; set; }

        [Required, MaxLength(20)]
        public string LetterType { get; set; } = string.Empty; // Inward / Outward

        [Required]
        public int LetterId { get; set; }

        [Required]
        public int UploadedBy { get; set; }
        [ForeignKey("UploadedBy")]
        public User? User { get; set; }

        [Required]
        public string FileUrl { get; set; } = string.Empty;

        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;
    }
}
