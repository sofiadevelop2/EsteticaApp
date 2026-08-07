using System;
using System.ComponentModel.DataAnnotations;
using CapaEntidad.Enums;

// Alias para resolver ambigüedad
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaEntidad.Entities
{
    public class CashMovement
    {
        [Key]
        public int MovementId { get; set; }
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public MovementType Type { get; set; } // int en BD
        public string ReferenceType { get; set; } = CashReferenceType.Sistema; // 'Venta', 'Gasto', 'Apertura'
        public int? ReferenceId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = ""; // Valor por defecto
        public DateTime Date { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; } = PaymentMethodEnum.Efectivo; // Valor por defecto
        public int? PaymentId { get; set; }
        
        // Auditoría
        public int CreatedBy { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime? CancelledAt { get; set; }
        public int? CancelledBy { get; set; }
        public string? CancellationReason { get; set; }

        // Relaciones - nullable para evitar errores de constructor
        public CashRegisterSession? Session { get; set; }
        public User? User { get; set; }
        public User? CreatedByUser { get; set; } // Asegurar existencia
        public User? CancelledByUser { get; set; } // Asegurar existencia

        // Métodos Factory para creación consistente
        public static CashMovement CreateOpeningMovement(int sessionId, int userId, decimal amount, int createdBy)
        {
            return new CashMovement
            {
                SessionId = sessionId,
                UserId = userId,
                Type = MovementType.Apertura,
                Amount = amount,
                Date = DateTime.Now,
                Description = "Apertura de Caja",
                CreatedBy = createdBy
            };
        }

        public static CashMovement CreateIncomeMovement(int sessionId, int userId, decimal amount, string description, string referenceType, PaymentMethodEnum paymentMethod, int? referenceId = null, int? paymentId = null)
        {
            return new CashMovement { SessionId = sessionId, UserId = userId, Type = MovementType.Ingreso, Amount = amount, Description = description, ReferenceType = referenceType, PaymentMethod = paymentMethod, ReferenceId = referenceId, PaymentId = paymentId, Date = DateTime.Now, CreatedBy = userId };
        }

        public static CashMovement CreateExpenseMovement(int sessionId, int userId, decimal amount, string description, string referenceType, PaymentMethodEnum paymentMethod, int? referenceId = null)
        {
            return new CashMovement { SessionId = sessionId, UserId = userId, Type = MovementType.Egreso, Amount = amount, Description = description, ReferenceType = referenceType, PaymentMethod = paymentMethod, ReferenceId = referenceId, Date = DateTime.Now, CreatedBy = userId };
        }

        public static CashMovement CreateAdjustmentMovement(int sessionId, int userId, decimal amount, string description, int createdBy)
        {
            return new CashMovement { SessionId = sessionId, UserId = userId, Type = MovementType.Ajuste, Amount = amount, Description = description, Date = DateTime.Now, CreatedBy = createdBy };
        }

        public static CashMovement CreateClosingMovement(int sessionId, int userId, decimal systemBalance, decimal reportedBalance, decimal difference, int createdBy)
        {
            return new CashMovement
            {
                SessionId = sessionId,
                UserId = userId,
                Type = MovementType.Ajuste, // Usamos Ajuste para registrar la diferencia al cierre
                Amount = difference,
                Description = $"Cierre de Caja. Sistema: {systemBalance:C2}, Reportado: {reportedBalance:C2}, Diferencia: {difference:C2}",
                Date = DateTime.Now,
                CreatedBy = createdBy
            };
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Description)) throw new InvalidOperationException("La descripción es obligatoria.");
        }

        public void Cancel(int cancelledBy, string reason)
        {
            IsCancelled = true; CancelledBy = cancelledBy; CancellationReason = reason; CancelledAt = DateTime.Now;
        }
    }
}
