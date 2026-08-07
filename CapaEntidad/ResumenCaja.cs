using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ResumenCaja
    {
        public decimal VentasFacturadas { get; set; }
        public decimal Abonos { get; set; }
        public decimal VentasInternas { get; set; }
        public decimal Ingresos { get; set; } // ingresos manuales
        public decimal Egresos { get; set; }
        public decimal ResultadoPeriodo => VentasFacturadas + Abonos + VentasInternas + Ingresos - Egresos;
    }

}
