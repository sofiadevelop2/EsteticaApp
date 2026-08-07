namespace CapaEntidad
{
    public class DeudaDetalleDTO
    {
        public decimal PendienteAbonos { get; set; }
        public decimal ReservasSinPago { get; set; }
        public decimal Total => PendienteAbonos + ReservasSinPago;
    }
}
