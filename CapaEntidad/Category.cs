// En CapaEntidad
using System.ComponentModel.DataAnnotations;
namespace CapaEntidad
{
    public class Category
    { 
        [Key]
        public int CategoryId { get; set; }
        [Required] 
        public string Name { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsForServices { get; set; } = false; // true = categoría de servicios, false = categoría de productos
    }
}