namespace CapaEntidad
{
    public class FlujoCajaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Comprobante { get; set; }
        public string Cliente { get; set; }
        public string Detalle { get; set; }
        public string Tipo { get; set; } // Ingreso/Egreso
        public decimal Monto { get; set; }
    }
}