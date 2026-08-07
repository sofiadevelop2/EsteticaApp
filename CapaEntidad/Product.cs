using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class Product
    {
        [Key] public int ProductId { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public int FormatId { get; set; }
        public decimal SellPrice { get; set; }
        public decimal CostPrice { get; set; } = 0; // Precio de costo
        public int StockQuantity { get; set; }
        public int MinStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsForSale { get; set; } = true; // Se vende al público
        public bool IsForInternalUse { get; set; } = true; // Uso interno del Spa

        // Relaciones (Navigation Properties)
        [ForeignKey("CategoryId")] public virtual Category Category { get; set; }
        [ForeignKey("BrandId")] public virtual Brand Brand { get; set; }
        [ForeignKey("FormatId")] public virtual Format Format { get; set; }

        // --- PROPIEDADES EXTRA PARA LA GRILLA (NO VAN A LA BD) ---

        [NotMapped]
        public string CategoryName => Category != null ? Category.Name : "---";

        [NotMapped]
        public string BrandName => Brand != null ? Brand.Name : "---";

        [NotMapped]
        public string FormatName => Format != null ? Format.Name : "---";

        [NotMapped]
        public string StockStatus => StockQuantity <= MinStock ? "BAJO" : "OK";
    }
}