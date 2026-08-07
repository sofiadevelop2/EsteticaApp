using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Payment
    {
        [Key] public int PaymentId { get; set; }
        public int SaleId { get; set; }
        public int MethodId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string ReferenceCode { get; set; } // Nro comprobante, lote tarjeta

        [ForeignKey("SaleId")] public virtual Sale Sale { get; set; }
        [ForeignKey("MethodId")] public virtual PaymentMethod Method { get; set; }
    }
}
