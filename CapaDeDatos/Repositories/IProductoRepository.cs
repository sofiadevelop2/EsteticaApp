using CapaEntidad;

namespace CapaDeDatos
{
    public interface IProductoRepository
    {
        Product ObtenerPorId(int id);
        List<Product> Listar(string busqueda, bool mostrarInactivos, bool soloBajoStock, bool soloPorVencer);
        List<Product> BuscarProductosParaVenta(string termino);
        void Guardar(Product p);
        void CambiarEstado(int id);
        void Eliminar(int id);
        bool TieneActividad(int productId);
        Product? BuscarPorNombre(string nombre, int excludeId);
        Product? BuscarPorBarcode(string barcode, int excludeId);

        List<Brand> ListarMarcas();
        void GuardarMarca(Brand m);
        void EliminarMarca(int id);
        bool ExisteNombreMarca(string nombre, int idExcluir);

        List<Format> ListarFormatos();
        void GuardarFormato(Format f);
        void EliminarFormato(int id);
        bool ExisteNombreFormato(string nombre, int idExcluir);
        void ActualizarProducto(Product p);

        bool ExisteNombreCategoria(string nombre, int idExcluir);
    }
}
