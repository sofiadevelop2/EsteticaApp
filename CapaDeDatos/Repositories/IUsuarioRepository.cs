using CapaEntidad;
using System.Collections.Generic;

namespace CapaDeDatos
{
    public interface IUsuarioRepository
    {
        void RegistrarAdmin(User admin);
        bool ExisteUsuarioAdmin();
        bool HayUsuarios();
        User ObtenerPorUsername(string username);
        User GetByUsername(string username);
        User GetById(int id);
        User GetByEmail(string email);
        void Add(User user);
        void Update(User user);
        List<User> Listar(string busqueda, bool mostrarInactivos);
        int ContarAdministradoresActivos();
        void EliminarFisico(int id);
        bool HayUsuariosRegistrados();
        bool ExisteUsuario(string username, string? firstName = null, string? lastName = null, int? excludeUserId = null);
        bool ExisteTelefono(string telefono, int? excludeUserId = null);
        User? BuscarPorUsername(string username, int excludeId);
        User? BuscarPorEmail(string email, int excludeId);
        User? BuscarPorDNI(string dni, int excludeId);
        bool TieneActividad(int userId);
    }
}
