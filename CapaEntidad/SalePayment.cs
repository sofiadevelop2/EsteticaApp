using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class SalePayment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [ForeignKey("Sale")]
        public int SaleId { get; set; }
        public virtual Sale Sale { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string PaymentMethod { get; set; } = SalePaymentMethod.Efectivo;

        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [StringLength(4)]
        public string? CardLastDigits { get; set; }

        // Cantidad de cuotas — aplica a Débito y Crédito.
        public int? Installments { get; set; }

        // Referencia externa de transferencia (queda como estaba).
        [StringLength(100)]
        public string? TransferReference { get; set; }

        // Entidad bancaria emisora de la tarjeta (texto libre desde el ticket de posnet).
        [StringLength(150)]
        public string? EntidadBancaria { get; set; }

        // Número de transacción / código de autorización del ticket de posnet.
        [StringLength(100)]
        public string? NumeroTransaccion { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}