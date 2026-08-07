// En CapaEntidad
using CapaEntidad;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CapaEntidad
{
    public class PasswordRecoveryToken
    {
        [Key] public int TokenId { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }

        [ForeignKey("UserId")] public virtual User User { get; set; }
    }
}