using System.ComponentModel.DataAnnotations;

namespace DeptCorrespondenceSystem.DTOs
{
    public class InwardLetterUpdateInput
    {
        [Required]
        public string LetterNo { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        public int FromDeptId { get; set; }
        public string? FromName { get; set; }
        public string? FromAddress { get; set; }
        public string? Priority { get; set; }
        public string? RefText { get; set; }
        public string Mode { get; set; } = "Post";

        public int? AssignedTo { get; set; }
    }
}
