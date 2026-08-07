using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public UsuarioRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public void RegistrarAdmin(User admin)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.Users.Add(admin);
            ctx.SaveChanges();
        }

        public bool ExisteUsuarioAdmin()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.Any(u => u.RoleId == RolIds.AdministradorGeneral || (u.Role != null && u.Role.Name == "Administrador General"));
        }

        public bool HayUsuarios()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.Any();
        }

        // --- Consultas ---
        public User ObtenerPorUsername(string username)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Username == username && u.IsActive);
        }

        public User GetByUsername(string username)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.FirstOrDefault(u => u.Username == username);
        }

        public User GetById(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.Include(u => u.Role).FirstOrDefault(u => u.UserId == id);
        }

        public User GetByEmail(string email)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.FirstOrDefault(u => u.Email == email);
        }

        // --- CRUD (Lo que llama tu Service) ---
        public void Add(User user)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.Users.Add(user);
            ctx.SaveChanges();
        }

        public void Update(User user)
        {
            using var ctx = _factory.CreateDbContext();
            // Buscar el usuario existente para evitar problemas de tracking
            var existingUser = ctx.Users.Find(user.UserId);
            if (existingUser == null)
                throw new InvalidOperationException($"Usuario con ID {user.UserId} no encontrado");

            // Actualizar solo los campos necesarios
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.DNI = user.DNI;
            existingUser.Username = user.Username;
            existingUser.RoleId = user.RoleId;
            existingUser.IsActive = user.IsActive;

            // Solo actualizar password si se proporcionó uno nuevo
            if (!string.IsNullOrWhiteSpace(user.PasswordHash) && user.PasswordHash != existingUser.PasswordHash)
                existingUser.PasswordHash = user.PasswordHash;

            ctx.SaveChanges();
        }

        public List<User> Listar(string busqueda, bool mostrarInactivos)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Users
                .Include(u => u.Role) // <--- OBLIGATORIO PARA VER EL ROL
                .AsQueryable();

            if (!mostrarInactivos) query = query.Where(u => u.IsActive);

            // Búsqueda
            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(u => u.FirstName.Contains(busqueda) ||
                                         u.LastName.Contains(busqueda) ||
                                         u.Username.Contains(busqueda));
            }

            return query.ToList();
        }

        public int ContarAdministradoresActivos()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users
                .Count(u => u.IsActive && (u.RoleId == RolIds.AdministradorGeneral || (u.Role != null && u.Role.Name == "Administrador General")));
        }

        public void EliminarFisico(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var user = ctx.Users.Find(id);
            if (user != null)
            {
                ctx.Users.Remove(user);
                ctx.SaveChanges();
            }
        }

        public bool HayUsuariosRegistrados()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.Any();
        }

        /// <summary>
        /// Verifica si ya existe un usuario (incluyendo inactivos)
        /// </summary>
        public bool ExisteUsuario(string username, string? firstName = null, string? lastName = null, int? excludeUserId = null)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(username))
                query = query.Where(u => u.Username.Trim().ToLower() == username.Trim().ToLower());

            if (!string.IsNullOrEmpty(firstName))
                query = query.Where(u => u.FirstName.Trim().ToLower() == firstName.Trim().ToLower());

            if (!string.IsNullOrEmpty(lastName))
                query = query.Where(u => u.LastName.Trim().ToLower() == lastName.Trim().ToLower());

            if (excludeUserId.HasValue)
                query = query.Where(u => u.UserId != excludeUserId.Value);

            return query.Any();
        }

        /// <summary>
        /// Verifica si ya existe un teléfono (incluyendo inactivos)
        /// </summary>
        public bool ExisteTelefono(string telefono, int? excludeUserId = null)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Users.AsNoTracking()
                .Where(u => u.PhoneNumber != null && u.PhoneNumber.Trim().ToLower() == telefono.Trim().ToLower());

            if (excludeUserId.HasValue)
                query = query.Where(u => u.UserId != excludeUserId.Value);

            return query.Any();
        }

        public User? BuscarPorUsername(string username, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.AsNoTracking()
                .FirstOrDefault(u => u.Username.ToLower() == username.ToLower() && u.UserId != excludeId);
        }

        public User? BuscarPorEmail(string email, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.AsNoTracking()
                .FirstOrDefault(u => u.Email != null && u.Email.ToLower() == email.ToLower() && u.UserId != excludeId);
        }

        public User? BuscarPorDNI(string dni, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Users.AsNoTracking()
                .FirstOrDefault(u => u.DNI != null && u.DNI == dni && u.UserId != excludeId);
        }

        public bool TieneActividad(int userId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales.Any(s => s.UserId == userId) ||
                   ctx.AuditLogs.Any(a => a.UserId == userId) ||
                   ctx.CashRegisterSessions.Any(c => c.UserId == userId);
        }

    }
}
