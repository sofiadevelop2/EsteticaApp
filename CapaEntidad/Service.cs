using CapaEntidad;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Service
    {
        [Key] public int ServiceId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool RequiresConsent { get; set; } = false;
        public bool IsActive { get; set; } = true;

        [ForeignKey("CategoryId")] public virtual Category Category { get; set; }
        public virtual ICollection<Professional> Professionals { get; set; } = new List<Professional>();
        public virtual ICollection<ServiceProduct> ServiceProducts { get; set; } = new List<ServiceProduct>();

        [NotMapped] public string CategoryName => Category?.Name ?? "Sin Categoría";
        [NotMapped] public string FormattedPrice => Price.ToString("C"); 
        [NotMapped] public string FormattedDuration => $"{DurationMinutes} min";
    }
}
