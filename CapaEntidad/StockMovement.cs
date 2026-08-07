using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class StockMovement
    {
            [Key] public int MovementId { get; set; }
            public int ProductId { get; set; }
            public int UserId { get; set; }
            public int QuantityChange { get; set; } // +Compra, -Venta
            public string Reason { get; set; }
            public DateTime MovementDate { get; set; } = DateTime.Now;
            public int StockBefore { get; set; }
            public int StockAfter { get; set; }
            public string Origin { get; set; } = StockOrigin.Manual;
            public int? SaleId { get; set; }

            [ForeignKey("ProductId")] public virtual Product Product { get; set; }
            [ForeignKey("UserId")] public virtual User User { get; set; }
            [ForeignKey("SaleId")] public virtual Sale? Sale { get; set; }
        }
    }