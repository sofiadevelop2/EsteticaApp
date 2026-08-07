using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class User
    {
        [Key] public int UserId { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? PhoneNumber { get; set; }
        public string DNI { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public int? RoleId { get; set; }
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
        public DateTime? CreatedAt { get; set; }
        [ForeignKey("RoleId")] public virtual Role? Role { get; set; }
        [NotMapped] public string FullName => $"{FirstName} {LastName}";
        [NotMapped] public string RoleName => Role != null ? Role.Name : "Sin Rol";
    }
}