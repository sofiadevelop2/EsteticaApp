using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class CajaResumenDTO
    {
        public decimal TotalVentas { get; set; }
        public decimal TotalAbonos { get; set; }
        public decimal TotalInternas { get; set; }
        public decimal TotalEgresos { get; set; }
    }
}
