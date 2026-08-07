using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad.Entities
{
    public class ClientBalanceMovement
    {
        [Key]
        public int MovementId { get; set; }
        public int ClientId { get; set; }
        public int? SaleId { get; set; }
        public decimal Amount { get; set; } // Negativo = deuda, Positivo = abono
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public DateTime MovementDate { get; set; }
        public string MovementType { get; set; } = LedgerMovementType.Payment; // PAYMENT, CHARGE, ADJUSTMENT
        public int? ReferenceId { get; set; }
        public string ReferenceType { get; set; } = LedgerReferenceType.Sale; // SALE, RESERVATION, MANUAL
        public string Observations { get; set; }
        public int CreatedBy { get; set; }
        
        // Propiedades de navegación
        public virtual Client Client { get; set; }
        public virtual Sale? Sale { get; set; }
        public virtual User User { get; set; }
    }
}
