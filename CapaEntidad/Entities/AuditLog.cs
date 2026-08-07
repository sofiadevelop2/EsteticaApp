using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad.Entities
{
    public class AuditLog
    {
        [Key]
        [Column("Id")]
        public int AuditId { get; set; }
        
        public DateTime Fecha { get; set; } = DateTime.Now;
        
        public int? UserId { get; set; }
        
        public string UserNameSnapshot { get; set; }
        
        public string Modulo { get; set; }
        
        public string Accion { get; set; }
        
        public string Detalles { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
