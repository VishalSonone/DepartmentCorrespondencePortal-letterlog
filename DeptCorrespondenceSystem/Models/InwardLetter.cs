using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptCorrespondenceSystem.Models
{
    public class InwardLetter
    {
        [Key]
        public int InwardId { get; set; }

        [Required, MaxLength(50)]
        public string LetterNo { get; set; } = string.Empty; // INW-YYYY-MM-DD-XXX
        [Required, MaxLength(50)]
        public string SystemGeneratedNo { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        // Dept or External Sender
        public int? FromDeptId { get; set; }
        [ForeignKey("FromDeptId")]
        public Department? FromDepartment { get; set; }

        [MaxLength(100)]
        public string? FromName { get; set; }

        [MaxLength(200)]
        public string? FromAddress { get; set; }

        [Required, MaxLength(10)]
        public string Priority { get; set; } = "Medium"; // Low/Medium/High

        public string? RefText { get; set; }

        [Required]
        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(20)]
        public string Mode { get; set; } = "Post"; // Email/Post/Hand

        // Clerk (CreatedBy)
        [Required]
        public int CreatedBy { get; set; }

        [ForeignKey("CreatedBy")]
        public User? Clerk { get; set; }

        // Staff (AssignedTo)
        public int? AssignedTo { get; set; }
        [ForeignKey("AssignedTo")]
        public User? Staff { get; set; }
    }
}
