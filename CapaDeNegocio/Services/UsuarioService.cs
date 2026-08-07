using CapaDeDatos;
using CapaEntidad;
using System.Linq;
using System.Text.RegularExpressions;

namespace CapaDeNegocio
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRoleRepository _roleRepo;
        private readonly IAuthService _authService;
        private readonly IAuditService _auditService;

        private static readonly Regex UsernamePattern =
            new(@"^[a-zA-Z0-9_]{3,20}$", RegexOptions.Compiled);

        public event Action? OnUsuariosCambiados;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IRoleRepository roleRepo,
            IAuthService authService,
            IAuditService auditService)
        {
            _usuarioRepository    = usuarioRepository    ?? throw new ArgumentNullException(nameof(usuarioRepository));
            _roleRepo             = roleRepo             ?? throw new ArgumentNullException(nameof(roleRepo));
            _authService          = authService          ?? throw new ArgumentNullException(nameof(authService));
            _auditService         = auditService         ?? throw new ArgumentNullException(nameof(auditService));
        }

        #region Setup

        public bool EsPrimeraEjecucion() => !_usuarioRepository.ExisteUsuarioAdmin();

        public void RegistrarPrimerAdministrador(User admin, string password)
        {
            if (string.IsNullOrWhiteSpace(admin.Username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Usuario y contraseña son obligatorios.");

            admin.PasswordHash = _authService.HashPassword(password);
            admin.IsActive     = true;
            admin.RoleId       = 1;
            _usuarioRepository.RegistrarAdmin(admin);

            _auditService.RegistrarLog(
                admin.UserId, admin.Username, "Usuarios", "CREAR",
                $"Primer administrador '{admin.Username}' ({admin.FirstName} {admin.LastName}) creado al inicializar el sistema.");
        }

        public bool ExisteAlgunUsuario() => _usuarioRepository.HayUsuarios();

        #endregion

        #region Validaciones internas

        private static void ValidarFormato(User usuario, string? passwordNuevo)
        {
            if (string.IsNullOrWhiteSpace(usuario.Username))
                throw new ReglaNegocioException("El nombre de usuario es obligatorio.");

            if (!UsernamePattern.IsMatch(usuario.Username))
                throw new ReglaNegocioException(
                    "El usuario solo puede contener letras, números y guión bajo (_), entre 3 y 20 caracteres.");

            if (string.IsNullOrWhiteSpace(usuario.FirstName) || !Validaciones.EsNombreValido(usuario.FirstName))
                throw new ReglaNegocioException(Validaciones.MensajeNombreInvalido("El nombre"));

            if (string.IsNullOrWhiteSpace(usuario.LastName) || !Validaciones.EsNombreValido(usuario.LastName))
                throw new ReglaNegocioException(Validaciones.MensajeNombreInvalido("El apellido"));

            if (usuario.RoleId == null || usuario.RoleId <= 0)
                throw new ReglaNegocioException("Debe seleccionar un rol.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                throw new ReglaNegocioException("El email es obligatorio.");
            if (!Validaciones.EsEmailValido(usuario.Email))
                throw new ReglaNegocioException(Validaciones.MensajeEmailInvalido());

            if (!string.IsNullOrWhiteSpace(passwordNuevo) &&
                (passwordNuevo.Length < 4 || passwordNuevo.Length > 20))
                throw new ReglaNegocioException("La contraseña debe tener entre 4 y 20 caracteres.");
        }

        #endregion

        #region CRUD (sync — compatibilidad con callers existentes)

        public List<User> BuscarUsuarios(string busqueda, bool mostrarInactivos) =>
            _usuarioRepository.Listar(busqueda, mostrarInactivos);

        public List<Role> ListarRoles() => _roleRepo.Listar();

        public void GuardarUsuario(User user, string plainPassword, string confirmPassword,
            int? currentUserId = null, string? currentUserName = null)
        {
            // 1. Normalización
            user.Username  = user.Username?.Trim().ToLower() ?? "";
            user.Email     = user.Email?.Trim().ToLower();
            user.FirstName = user.FirstName?.Trim() ?? "";
            user.LastName  = user.LastName?.Trim() ?? "";
            user.DNI       = string.IsNullOrWhiteSpace(user.DNI) ? "" : Validaciones.NormalizarDNI(user.DNI);

            // 2. Validación de formato (nuevo)
            ValidarFormato(user, string.IsNullOrWhiteSpace(plainPassword) ? null : plainPassword);

            bool esNuevo = user.UserId == 0;
            if (string.IsNullOrWhiteSpace(user.DNI))
                throw new ReglaNegocioException("El DNI es obligatorio.");

            if (!string.IsNullOrWhiteSpace(user.DNI) && !Validaciones.EsDNIArgentinaValido(user.DNI))
                throw new ReglaNegocioException(Validaciones.MensajeDNIInvalido());

            // 3. Auto-edición de rol bloqueada (sync)
            if (!esNuevo && SesionActual.HaySesion && user.UserId == SesionActual.Usuario.UserId)
            {
                var original = _usuarioRepository.GetById(user.UserId);
                if (original != null && original.RoleId != user.RoleId)
                    throw new ReglaNegocioException("No podés cambiar tu propio rol.");
            }

            // 4. Duplicados
            var existeUser = _usuarioRepository.GetByUsername(user.Username);
            if (existeUser != null && existeUser.UserId != user.UserId)
                throw new ReglaNegocioException($"El nombre de usuario '{user.Username}' ya existe.");

            if (!string.IsNullOrWhiteSpace(user.PhoneNumber) &&
                _usuarioRepository.ExisteTelefono(user.PhoneNumber, user.UserId))
                throw new ReglaNegocioException($"El teléfono '{user.PhoneNumber}' ya está registrado.");

            var mismoEmail = _usuarioRepository.BuscarPorEmail(user.Email, user.UserId);
            if (mismoEmail != null)
                throw new ReglaNegocioException($"El email '{user.Email}' ya está registrado.");

            var mismoDni = _usuarioRepository.BuscarPorDNI(user.DNI!, user.UserId);
            if (mismoDni != null)
                throw new ReglaNegocioException($"El DNI '{user.DNI}' ya está registrado.");

            // 5. Contraseña
            if (esNuevo)
            {
                if (string.IsNullOrWhiteSpace(plainPassword))
                    throw new ReglaNegocioException("La contraseña es obligatoria para nuevos usuarios.");
                if (plainPassword != confirmPassword)
                    throw new ReglaNegocioException("Las contraseñas no coinciden.");
                user.PasswordHash = _authService.HashPassword(plainPassword);
                _usuarioRepository.Add(user);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(plainPassword))
                {
                    if (plainPassword != confirmPassword)
                        throw new ReglaNegocioException("Las contraseñas no coinciden.");
                    user.PasswordHash = _authService.HashPassword(plainPassword);
                }
                _usuarioRepository.Update(user);
            }

            // 6. Auditoría
            var rol = _roleRepo.Listar().FirstOrDefault(r => r.RoleId == user.RoleId);
            string accion  = esNuevo ? "CREAR" : "EDITAR";
            string detalle = esNuevo
                ? $"Usuario '{user.Username}' creado. Nombre: {user.FirstName} {user.LastName}, Rol: {rol?.Name ?? "?"}, Activo: {user.IsActive}"
                : $"Usuario '{user.Username}' (ID: {user.UserId}) editado. Nombre: {user.FirstName} {user.LastName}, Rol: {rol?.Name ?? "?"}, Activo: {user.IsActive}";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Usuarios", accion, detalle);
            OnUsuariosCambiados?.Invoke();
        }

        public void CambiarEstado(int userId, int? currentUserId = null, string? currentUserName = null)
        {
            var user = _usuarioRepository.GetById(userId);
            if (user == null) return;

            if (user.IsActive && user.Role?.Name == "Administrador" &&
                _usuarioRepository.ContarAdministradoresActivos() <= 1)
                throw new ReglaNegocioException("No puedes desactivar al único Administrador del sistema.");

            user.IsActive = !user.IsActive;
            _usuarioRepository.Update(user);

            string estadoAnterior = user.IsActive ? "Inactivo" : "Activo";
            string estadoNuevo    = user.IsActive ? "Activo"   : "Inactivo";
            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Usuarios", "CAMBIAR ESTADO",
                $"Usuario '{user.Username}' (ID: {userId}) cambió de '{estadoAnterior}' a '{estadoNuevo}'.");
            OnUsuariosCambiados?.Invoke();
        }

        public void EliminarDefinitivo(int id, int? currentUserId = null, string? currentUserName = null)
        {
            // No puede eliminarse a sí mismo
            if (SesionActual.HaySesion && id == SesionActual.Usuario.UserId)
                throw new ReglaNegocioException("No podés eliminar tu propio usuario.");

            var user = _usuarioRepository.GetById(id);
            if (user != null && user.Role?.Name == "Administrador" &&
                _usuarioRepository.ContarAdministradoresActivos() <= 1)
                throw new ReglaNegocioException("No puedes eliminar al único Administrador del sistema.");

            // Bloquear si tiene historial
            if (_usuarioRepository.TieneActividad(id))
                throw new ReglaNegocioException(
                    "No se puede eliminar: el usuario tiene historial de ventas, movimientos de caja o registros de auditoría.");

            string detalle = $"Usuario '{user?.Username}' (ID: {id}) eliminado permanentemente.";
            if (user != null)
                detalle += $" Nombre: {user.FirstName} {user.LastName}, Rol: {user.Role?.Name ?? "N/A"}";

            _usuarioRepository.EliminarFisico(id);
            OnUsuariosCambiados?.Invoke();
            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Usuarios", "ELIMINAR", detalle);
        }

        public void ResetearPasswordAdmin(int usuarioId, string nuevaPassword,
            int? currentUserRoleId = null, int? currentUserId = null, string? currentUserName = null)
        {
            if (currentUserRoleId != RolIds.AdministradorGeneral)
                throw new InvalidOperationException("Solo un administrador puede resetear contraseñas.");

            if (string.IsNullOrWhiteSpace(nuevaPassword) || nuevaPassword.Length < 6)
                throw new ArgumentException("La nueva contraseña debe tener al menos 6 caracteres.");

            var usuario = _usuarioRepository.GetById(usuarioId)
                ?? throw new InvalidOperationException("Usuario no encontrado.");

            usuario.PasswordHash = _authService.HashPassword(nuevaPassword);
            _usuarioRepository.Update(usuario);

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Usuarios", "RESET PASSWORD",
                $"Contraseña reseteada para usuario ID {usuarioId} ({usuario.Username})");
        }

        #endregion

        #region Validación de duplicados

        public bool ExisteUsuario(string username, string? firstName = null,
            string? lastName = null, int? excludeUserId = null) =>
            _usuarioRepository.ExisteUsuario(username, firstName, lastName, excludeUserId);

        #endregion

        #region Autenticación

        public User Autenticar(string username, string password)
        {
            // Busca sin filtrar por IsActive para poder dar el mensaje correcto de "cuenta desactivada"
            var userBasic = _usuarioRepository.GetByUsername(username?.Trim().ToLower() ?? string.Empty);

            if (userBasic == null ||
                string.IsNullOrWhiteSpace(userBasic.PasswordHash) ||
                !userBasic.PasswordHash.StartsWith("$2") ||
                !BCrypt.Net.BCrypt.Verify(password, userBasic.PasswordHash))
                throw new ReglaNegocioException("Usuario o contraseña incorrectos.");

            // El check de estado va DESPUÉS de verificar credenciales
            if (!userBasic.IsActive)
                throw new ReglaNegocioException("Tu cuenta está desactivada. Contactá al administrador.");

            // Recarga con Role para la sesión
            return _usuarioRepository.GetById(userBasic.UserId);
        }

        public List<User> ObtenerTodos() => _usuarioRepository.Listar("", true);

        public List<User> ObtenerPorRol(int roleId)
            => _usuarioRepository.Listar("", false).Where(u => u.RoleId == roleId).ToList();

        #endregion
    }
}
