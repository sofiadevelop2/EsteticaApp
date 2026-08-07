using System;

namespace CapaEntidad
{
    public class VentaPendienteDTO
    {
        public int SaleId { get; set; }
        public string NumeroVenta { get; set; }
        public string ClientName { get; set; }
        public string Detalle { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal SaldoPendiente { get; set; }
        public DateTime FechaUltimoAbono { get; set; }
    }
}