using CapaDeDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaDeNegocio
{
    public class ServicioService
    {
        private readonly IServicioRepository _servRepo;
        private readonly ICategoriaRepository _catRepo;
        private readonly IAuditService _auditService;
        public event Action? OnServiciosChanged;
        public event Action? CategoriasActualizadas;

        public ServicioService(IServicioRepository servRepo, ICategoriaRepository catRepo, IAuditService auditService)
        {
            _servRepo = servRepo;
            _catRepo = catRepo;
            _auditService = auditService;
        }

        public void GuardarCategoria(Category c, int? currentUserId = null, string? currentUserName = null)
        {
            _catRepo.Guardar(c);
            CategoriasActualizadas?.Invoke();

            string detalle = $"Categoría '{c.Name}' (ID: {c.CategoryId}) guardada";
            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Servicios", "GUARDAR CATEGORÍA", detalle);
        }

        public void EliminarCategoria(int id, int? currentUserId = null, string? currentUserName = null)
        {
            if (_servRepo.CategoriaEnUso(id))
                throw new InvalidOperationException("No se puede eliminar: hay servicios que usan esta categoría.");

            var categoria = _catRepo.Listar().FirstOrDefault(c => c.CategoryId == id);
            if (categoria != null)
            {
                _catRepo.Eliminar(id);
                CategoriasActualizadas?.Invoke();

                string detalle = $"Categoría '{categoria.Name}' (ID: {id}) eliminada";
                _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Servicios", "ELIMINAR CATEGORÍA", detalle);
            }
        }

        public Service ObtenerPorId(int id)
        {
            return _servRepo.ObtenerPorId(id);
        }

        public List<Service> ListarActivos()
        {
            return _servRepo.ListarActivos();
        }

        public List<Service> BuscarServicios(string busqueda, bool mostrarInactivos)
        {
            return _servRepo.Listar(busqueda, mostrarInactivos);
        }

        // --- PERSISTENCIA ---
        public void GuardarServicio(Service servicio, int? currentUserId = null, string? currentUserName = null)
        {
            if (servicio == null) throw new ArgumentNullException(nameof(servicio));

            // 1. Normalización
            servicio.Name = servicio.Name?.Trim().ToUpper();

            // 2. Formato
            ValidarFormato(servicio);

            // 3. Duplicados
            ValidarDuplicados(servicio);

            // 4. Desactivación con citas activas
            bool esNuevo = servicio.ServiceId == 0;
            if (!esNuevo && !servicio.IsActive)
            {
                var existente = _servRepo.ObtenerPorId(servicio.ServiceId);
                if (existente != null && existente.IsActive && _servRepo.TieneReservasActivas(servicio.ServiceId))
                    throw new InvalidOperationException(
                        $"No se puede desactivar '{servicio.Name}' porque tiene citas pendientes o confirmadas.\n" +
                        "Primero cancele o complete las citas activas.");
            }

            _servRepo.Guardar(servicio);
            OnServiciosChanged?.Invoke();

            // 5. Auditoría
            string accion = esNuevo ? "CREAR" : "EDITAR";
            string detalle = esNuevo
                ? $"Servicio '{servicio.Name}' creado. Precio: ${servicio.Price:N2}, Duración: {servicio.DurationMinutes} min"
                : $"Servicio '{servicio.Name}' (ID: {servicio.ServiceId}) editado. Precio: ${servicio.Price:N2}, Duración: {servicio.DurationMinutes} min";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Servicios", accion, detalle);
        }

        private static void ValidarFormato(Service servicio)
        {
            if (string.IsNullOrWhiteSpace(servicio.Name))
                throw new ArgumentException("El nombre del servicio es obligatorio.");
            if (servicio.Price <= 0)
                throw new ArgumentException("El precio debe ser un valor positivo.");
            if (servicio.CategoryId <= 0)
                throw new ArgumentException("Debe seleccionar una categoría válida.");
            if (servicio.DurationMinutes <= 0)
                throw new ArgumentException("La duración debe ser mayor a 0 minutos.");
            if (servicio.DurationMinutes > 480)
                throw new ArgumentException("La duración no puede exceder 480 minutos (8 horas).");
        }

        private void ValidarDuplicados(Service servicio)
        {
            var mismo = _servRepo.BuscarPorNombreYCategoria(servicio.Name!, servicio.CategoryId, servicio.ServiceId);
            if (mismo != null)
            {
                string sufijo = mismo.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                throw new InvalidOperationException($"El servicio '{servicio.Name}' ya existe en esta categoría.{sufijo}");
            }
        }

        public void CambiarEstadoServicio(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var servicio = _servRepo.ObtenerPorId(id);
            if (servicio != null)
            {
                if (servicio.IsActive && _servRepo.TieneReservasActivas(id))
                    throw new InvalidOperationException(
                        $"No se puede desactivar '{servicio.Name}' porque tiene citas pendientes o confirmadas.\n" +
                        "Primero cancele o complete las citas activas.");

                string estadoAnterior = servicio.IsActive ? "Activo" : "Inactivo";
                servicio.IsActive = !servicio.IsActive;
                string estadoNuevo = servicio.IsActive ? "Activo" : "Inactivo";

                _servRepo.CambiarEstado(id);
                OnServiciosChanged?.Invoke();

                string detalle = $"Servicio '{servicio.Name}' (ID: {id}) cambió de '{estadoAnterior}' a '{estadoNuevo}'";
                _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Servicios", "CAMBIAR ESTADO", detalle);
            }
        }

        public void EliminarDefinitivo(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var servicio = _servRepo.ObtenerPorId(id);
            if (servicio == null) return;

            if (_servRepo.TieneActividad(id))
                throw new InvalidOperationException(
                    $"No se puede eliminar '{servicio.Name}' porque tiene reservas o ventas asociadas.\n" +
                    "Use 'Desactivar' para ocultar el servicio sin perder el historial.");

            string detalle = $"Servicio '{servicio.Name}' (ID: {id}) eliminado permanentemente";
            detalle += $", Precio: ${servicio.Price:N2}, Duración: {servicio.DurationMinutes} min";

            _servRepo.EliminarFisico(id);
            OnServiciosChanged?.Invoke();

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Servicios", "ELIMINAR", detalle);
        }

        public List<Category> ListarCategorias() => _catRepo.Listar(isForServices: true); // Solo categorías de SERVICIOS
    }
}