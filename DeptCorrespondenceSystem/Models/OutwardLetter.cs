using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptCorrespondenceSystem.Models
{
    public class OutwardLetter
    {
        [Key]
        public int OutwardId { get; set; }

        [Required, MaxLength(50)]
        public string LetterNo { get; set; } = string.Empty; // Printed on letter

        [Required, MaxLength(50)]
        public string SystemGeneratedNo { get; set; } = string.Empty; // OUT-ddMMyyyy-XXX

        [Required, MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        // Dept or External Recipient
        public int? ToDeptId { get; set; }
        [ForeignKey("ToDeptId")]
        public Department? ToDepartment { get; set; }

        [MaxLength(100)]
        public string? ToName { get; set; }

        public string? RefText { get; set; }

        [Required]
        public DateTime SentDate { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(20)]
        public string Mode { get; set; } = "Post"; // Email/Post/Hand

        // Clerk (CreatedBy)
        [Required]
        public int CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public User? Clerk { get; set; }

        // Staff (SenderStaff)
        public int? SenderStaff { get; set; }
        [ForeignKey("SenderStaff")]
        public User? Staff { get; set; }
    }
}
