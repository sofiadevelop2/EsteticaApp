using CapaEntidad;

namespace CapaDeDatos
{
    public interface IReportRepository
    {
        List<Sale> ObtenerVentasConDetalles(DateTime desde, DateTime hasta);
        List<SalePayment> ObtenerPagosPorPeriodo(DateTime desde, DateTime hasta);
        List<Product> ObtenerProductosConCategoriaMarca();
        List<StockMovement> ObtenerMovimientosUsoInterno(DateTime desde, DateTime hasta);
        List<Sale> ObtenerVentasPendientesConCliente();
        Client? ObtenerClientePorId(int clientId);
        Professional? ObtenerProfesionalPorId(int profesionalId);
    }
}
