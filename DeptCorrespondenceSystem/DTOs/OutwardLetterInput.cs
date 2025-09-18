namespace DeptCorrespondenceSystem.DTOs
{
    public class OutwardLetterInput
    {
        public string LetterNo { get; set; } = string.Empty;   // Printed no
        public string Subject { get; set; } = string.Empty;
        public int? ToDeptId { get; set; }
        public string? ToName { get; set; }
        public string? RefText { get; set; }
        public string Mode { get; set; } = "Post";
        public int CreatedBy { get; set; }    // Clerk
        public int? SenderStaff { get; set; } // Staff
    }
}
