using CapaEntidad;

namespace CapaDeNegocio
{
    public interface ITicketService
    {
        string GenerarTicketPDF(Sale venta);
    }
}
