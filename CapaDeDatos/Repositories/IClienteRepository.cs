using CapaEntidad;
using CapaEntidad.Entities;

namespace CapaDeDatos
{
    public interface IClienteRepository
    {
        Client ObtenerPorId(int id);
        List<Client> Listar(string busqueda = "", bool mostrarInactivos = false);
        void Guardar(Client cliente);
        void EliminarFisico(int id);
        decimal ObtenerDeudaCliente(int clientId);
        DeudaDetalleDTO ObtenerDeudaDetallada(int clientId);
        Dictionary<int, DeudaDetalleDTO> ObtenerDeudaDetalladaBatch(List<int> clientIds);
        bool TieneActividad(int clientId);
        bool TieneReservasActivas(int clientId);
        Client? BuscarPorNombreCompleto(string firstName, string lastName, int excludeId);
        Client? BuscarPorEmail(string email, int excludeId);
        Client? BuscarPorDNI(string dni, int excludeId);
        List<Client> BuscarParaAutocomplete(string termino);


        // Balance
        void GuardarMovimientoBalance(ClientBalanceMovement movimiento);
        System.Collections.Generic.List<ClientBalanceMovement> ObtenerMovimientosPorVenta(int saleId);
    }
}
