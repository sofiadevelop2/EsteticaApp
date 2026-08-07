namespace CapaPresentacionUI
{
    public class ItemCarritoViewModel
    {
        public int Id { get; set; }
        public string Tipo { get; set; } // "Producto" or "Servicio"
        public string Descripcion { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => PrecioUnitario * Cantidad;

        public int? ProductId { get; set; }
        public int? ServiceId { get; set; }
        public int? ReservaOrigenId { get; set; }
        public int? OriginalSaleId { get; set; }
        public int StockMaximo { get; set; }
    }
}
