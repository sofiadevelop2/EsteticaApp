using CapaEntidad;

namespace CapaDeDatos
{
    public interface IServicioRepository
    {
        Service ObtenerPorId(int id);
        List<Service> Listar(string busqueda, bool mostrarInactivos);
        List<Service> ListarActivos();
        void Guardar(Service servicio);
        void CambiarEstado(int id);
        void EliminarFisico(int id);
        Service? BuscarPorNombreYCategoria(string nombre, int categoriaId, int excludeId);
        bool TieneActividad(int serviceId);
        bool TieneReservasActivas(int serviceId);
        bool CategoriaEnUso(int categoryId);
    }
}
