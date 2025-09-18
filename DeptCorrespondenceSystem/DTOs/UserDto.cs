namespace DeptCorrespondenceSystem.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }   // optional for update
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff";
        public bool IsActive { get; set; } = true;

        public String Password { get; set; } = string.Empty; // only for creation

    }
}
