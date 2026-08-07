using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class Professional
    {
        [Key] public int ProfessionalId { get; set; }
        public int? UserId { get; set; } // Opcional: si el profesional también es usuario del sistema
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Matricula { get; set; }
        public string DNI { get; set; }
        public bool IsActive { get; set; } = true;

        // Relación Muchos a Muchos con Servicios
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}