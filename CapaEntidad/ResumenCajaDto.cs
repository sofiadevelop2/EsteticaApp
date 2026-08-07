using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ResumenCajaDto
    {
        [Key]
        public decimal TotalVentas { get; set; }
        public decimal TotalAbonos { get; set; }
        public decimal TotalInternas { get; set; }
        public decimal TotalEgresos { get; set; }
    }
}
