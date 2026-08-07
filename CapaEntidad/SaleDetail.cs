﻿using System.ComponentModel.DataAnnotations;

namespace CapaEntidad
{
    public class SaleDetail
    {
        [Key]
        public int DetailId { get; set; }
        public int SaleId { get; set; }

        // En tu DB: ProductId Checked -> int?
        public int? ProductId { get; set; }

        // En tu DB: ServiceId Checked -> int?
        public int? ServiceId { get; set; }

        // Para identificar si este detalle es un abono de otra venta
        public int? OriginalSaleId { get; set; }

        // En tu DB: ItemName Unchecked -> string (Obligatorio)
        public string ItemName { get; set; } = string.Empty;

        // En tu DB: Quantity Unchecked -> int
        public int Quantity { get; set; }

        // En tu DB: UnitPrice Unchecked -> decimal
        public decimal UnitPrice { get; set; }

        // En tu DB: SubTotal Unchecked -> decimal
        public decimal SubTotal { get; set; }
        public virtual Product Product { get; set; }
        public virtual Sale Sale { get; set; }
    }
}