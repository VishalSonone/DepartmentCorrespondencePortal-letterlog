namespace DeptCorrespondenceSystem.DTOs
{
    public class InwardLetterInput
    {
        public string LetterNo { get; set; } = string.Empty;   // Clerk enters printed no
        public string Subject { get; set; } = string.Empty;
        public int FromDeptId { get; set; }
        public string FromName { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string Priority { get; set; } = "Normal";
        public string RefText { get; set; } = string.Empty;
        public string Mode { get; set; } = "Post";
        public int CreatedBy { get; set; }   // Clerk userId
        public int AssignedTo { get; set; }  // Staff userId
    }

}
