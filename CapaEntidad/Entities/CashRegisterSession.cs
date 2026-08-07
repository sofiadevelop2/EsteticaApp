using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CapaEntidad.Enums;

namespace CapaEntidad.Entities
{
    public class CashRegisterSession
    {
        [Key]
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public decimal InitialBalance { get; set; }
        
        // En tu BD vi FinalBalance, pero en el código usábamos ClosingBalanceReported.
        // Usaremos ClosingBalanceReported para ser consistentes con la lógica de cierre.
        public decimal? ClosingBalanceReported { get; set; } 
        public decimal? SystemBalance { get; set; }
        public decimal? OpeningBalanceReported { get; set; }
        
        public CashRegisterStatus Status { get; set; } // int en BD
        
        public int CreatedBy { get; set; }
        public int? ClosedBy { get; set; }
        public string? Notes { get; set; }

        // Relaciones
        public User User { get; set; }
        public User? CreatedByUser { get; set; } // Asegurar existencia
        public User? ClosedByUser { get; set; }  // Asegurar existencia
        public List<CashMovement> Movements { get; set; }

        public void Close(decimal reportedBalance, int closedByUserId, string? notes)
        {
            ClosingBalanceReported = reportedBalance; ClosedBy = closedByUserId; Notes = notes; Status = CashRegisterStatus.Cerrada; CloseDate = DateTime.Now;
        }

        public void ValidateCanAddMovement()
        {
            if (Status != CashRegisterStatus.Abierta) throw new InvalidOperationException("La caja no está abierta.");
        }
    }
}
