using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DeptCorrespondenceSystem.Models
{
    [Index(nameof(Email), IsUnique = true)]   // ✅ Email must be unique
    [Index(nameof(Phone), IsUnique = true)]   // ✅ Phone must be unique
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, Phone, MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = "Staff"; // Clerk / Staff / Admin

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [JsonIgnore]
        public ICollection<InwardLetter>? InwardLettersCreated { get; set; }
        [JsonIgnore]
        public ICollection<InwardLetter>? InwardLettersAssigned { get; set; }
        [JsonIgnore]
        public ICollection<OutwardLetter>? OutwardLettersCreated { get; set; }
        [JsonIgnore]
        public ICollection<OutwardLetter>? OutwardLettersSent { get; set; }
    }
}
