using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ItemVentaDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Type { get; set; } // "Producto" o "Servicio"
        public int Stock { get; set; }
        public int MinStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Duration { get; set; } // minutos (0 para productos)
    }
}
