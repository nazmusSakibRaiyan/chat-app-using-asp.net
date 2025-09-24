using System.ComponentModel.DataAnnotations;

namespace ChatCollaborationApi.Models
{
    public enum UserRole
    {
        User = 0,
        Moderator = 1,
        Admin = 2
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ProfilePictureUrl { get; set; }

        [StringLength(1000)]
        public string? Bio { get; set; }

        public UserRole Role { get; set; } = UserRole.User;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public DateTime? LastLoginAt { get; set; }

        // Navigation properties for future chat functionality
        // public ICollection<Message> Messages { get; set; } = new List<Message>();
        // public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}