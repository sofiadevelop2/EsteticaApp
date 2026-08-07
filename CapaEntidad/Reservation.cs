using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }
        public int? ClientId { get; set; }
        public int ProfessionalId { get; set; }
        public int? ServiceId { get; set; }

        public DateTime Date { get; set; }
        public DateTime EndDate { get; set; }

        public decimal AgreedPrice { get; set; }
        public string Status { get; set; } = ReservationStatus.Pendiente;
        public bool IsBlock { get; set; }
        public string? BlockReason { get; set; }
        public string? Title { get; set; }

        public int? SaleId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Observation { get; set; }

        // Navegación
        [ForeignKey("ClientId")] public virtual Client? Client { get; set; }
        [ForeignKey("ServiceId")] public virtual Service? Service { get; set; }
        [ForeignKey("ProfessionalId")] public virtual Professional Professional { get; set; }
        [ForeignKey("SaleId")] public virtual Sale? Sale { get; set; }

        // Auxiliares Grilla
        [NotMapped] public string ClienteNombre => Client?.FullName ?? "Cliente Casual";
        [NotMapped] public string ServicioNombre => Service?.Name ?? "—";
        [NotMapped] public string ProfesionalNombre => Professional?.FullName ?? "—";
    }
}