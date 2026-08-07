using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    /// <summary>
    /// Asocia un Producto (uso profesional) con un Servicio, indicando cuántas
    /// unidades del producto se consumen cada vez que se presta el servicio.
    /// Usado por el descuento automático de stock al completar una reserva.
    /// </summary>
    public class ServiceProduct
    {
        [Key] public int ServiceProductId { get; set; }

        public int ServiceId { get; set; }
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad consumida por atención. Decimal para soportar consumos
        /// fraccionarios (ej. 0.5 envase, 2.5 g) — el cálculo de descuento
        /// de stock decidirá cómo redondear según el tipo de producto.
        /// </summary>
        public decimal Quantity { get; set; }

        [ForeignKey(nameof(ServiceId))] public virtual Service? Service { get; set; }
        [ForeignKey(nameof(ProductId))] public virtual Product? Product { get; set; }
    }
}
