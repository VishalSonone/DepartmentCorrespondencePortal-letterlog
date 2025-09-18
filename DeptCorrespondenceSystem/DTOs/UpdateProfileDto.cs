namespace DeptCorrespondenceSystem.DTOs
{
    public class UpdateProfileDto
    {
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? PasswordHash { get; set; }  // optional
    }
}
