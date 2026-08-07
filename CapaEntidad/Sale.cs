using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CapaEntidad
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        // En tu DB: SaleDate datetime Checked (Permite Null) -> DateTime?
        public DateTime? SaleDate { get; set; }

        // En tu DB: ClientId int Checked -> int?
        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        // En tu DB: ProfessionalId int Checked -> int?
        public int? ProfessionalId { get; set; }

        // En tu DB: ReservationId int Checked -> int?
        public int? ReservationId { get; set; }

        // En tu DB: TotalAmount Unchecked -> decimal (Obligatorio)
        public decimal TotalAmount { get; set; }

        // En tu DB: IsInternalSale bit NOT NULL → bool (default false)
        public bool IsInternalSale { get; set; }

        // En tu DB: Status Unchecked -> string (Obligatorio)
        public string Status { get; set; } = SaleStatus.Pendiente;

        // En tu DB: AmountPaid Checked (Raro, pero permite null) -> decimal?
        public decimal? AmountPaid { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        // En tu DB: UsuarioNombre Checked -> string?
        public string? UsuarioNombre { get; set; }

        // En tu DB: NumeroVenta Checked -> string? (ESTE ERA EL ERROR COMÚN)
        public string? NumeroVenta { get; set; }

        // En tu DB: PaymentMethod Checked -> string?
        public string? PaymentMethod { get; set; }

        // Ruta al archivo del ticket/comprobante PDF
        public string? TicketPath { get; set; }

        public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
        public ICollection<SalePayment> Payments { get; set; } = new List<SalePayment>();
    }
}