using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CapaEntidad
{
    public class Client
    {
        [Key] public int ClientId { get; set; }
        [Required] public string FirstName { get; set; }
        [Required] public string LastName { get; set; }
        public string DNI { get; set; }   // Obligatorio y único (ver ClienteService + UX_Clients_DNI)
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        // -----------------------------------
        public string? Allergies { get; set; }
        public string? Conditions { get; set; }
        public string? ClientPreferences { get; set; }
        public bool InformedConsentSigned { get; set; }
        public string? ConsentStatus { get; set; }
        public DateTime? ConsentSignedAt { get; set; }
        public string? ConsentDocumentPath { get; set; }
        /// <summary>
        /// Límite de deuda pendiente permitida al cliente. null = sin límite.
        /// El chequeo se hace en el checkout: (deuda actual + saldo pendiente de la venta nueva) &gt; CreditLimit → bloquea.
        /// </summary>
        public decimal? CreditLimit { get; set; }

        [NotMapped] public string FullName => $"{FirstName} {LastName}";
    }
}
