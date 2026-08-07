using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class MovimientoCajaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Comprobante { get; set; }
        public string Cliente { get; set; }
        public string Detalle { get; set; } // O Descripción
        public string Descripcion { get; set; } // Alias para compatibilidad
        public string Tipo { get; set; }
        public decimal Monto { get; set; }
    }
}
