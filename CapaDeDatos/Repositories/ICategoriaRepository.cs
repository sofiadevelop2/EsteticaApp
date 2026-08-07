using CapaEntidad;

namespace CapaDeDatos
{
    public interface ICategoriaRepository
    {
        List<Category> Listar(bool? isForServices = null);
        void Guardar(Category categoria);
        void Eliminar(int id);
    }
}
