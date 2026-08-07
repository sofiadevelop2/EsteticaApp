using CapaDeDatos;
using CapaEntidad;
using CapaEntidad.Entities;

namespace CapaDeNegocio
{
    public class ClienteService
    {
        private readonly IClienteRepository _repo;
        private readonly IAuditService _auditService;
        public event Action? OnClientesChanged;

        public ClienteService(IClienteRepository repo, IAuditService auditService)
        {
            _repo = repo;
            _auditService = auditService;
        }

        public Client ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public List<Client> BuscarClientes(string busqueda, bool mostrarInactivos)
            => _repo.Listar(busqueda, mostrarInactivos);

        public List<Client> BuscarParaAutocomplete(string termino)
            => _repo.BuscarParaAutocomplete(termino);

        public decimal ObtenerDeudaCliente(int clientId) => _repo.ObtenerDeudaCliente(clientId);
        public DeudaDetalleDTO ObtenerDeudaDetallada(int clientId) => _repo.ObtenerDeudaDetallada(clientId);
        public Dictionary<int, DeudaDetalleDTO> ObtenerDeudaDetalladaBatch(List<int> clientIds) => _repo.ObtenerDeudaDetalladaBatch(clientIds);

        // ── Guardar ──────────────────────────────────────────────────────────

        public void GuardarCliente(Client cliente, int? currentUserId = null, string? currentUserName = null)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));

            // 1. Normalización
            var textInfo = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
            cliente.FirstName   = textInfo.ToTitleCase(cliente.FirstName?.Trim().ToLower() ?? "");
            cliente.LastName    = textInfo.ToTitleCase(cliente.LastName?.Trim().ToLower() ?? "");
            cliente.Email       = cliente.Email?.Trim().ToLower();
            cliente.PhoneNumber = cliente.PhoneNumber?.Trim();
            if (!string.IsNullOrWhiteSpace(cliente.DNI))
                cliente.DNI = Validaciones.NormalizarDNI(cliente.DNI);

            // 2. Formato
            ValidarFormato(cliente);

            // 3. Duplicados
            ValidarDuplicados(cliente);

            bool esNuevo = cliente.ClientId == 0;
            if (esNuevo) cliente.CreatedAt = DateTime.Now;

            if (!esNuevo && !cliente.IsActive)
            {
                var existente = _repo.ObtenerPorId(cliente.ClientId);
                if (existente != null && existente.IsActive && _repo.TieneReservasActivas(cliente.ClientId))
                    throw new InvalidOperationException(
                        $"No se puede desactivar a '{cliente.FirstName} {cliente.LastName}' porque tiene citas pendientes o confirmadas.\n" +
                        "Primero cancele o complete las citas activas.");
            }

            _repo.Guardar(cliente);
            OnClientesChanged?.Invoke();

            string accion  = esNuevo ? "CREAR" : "EDITAR";
            string detalle = esNuevo
                ? $"Cliente '{cliente.FirstName} {cliente.LastName}' creado. Email: {cliente.Email ?? "N/A"}, Tel: {cliente.PhoneNumber}"
                : $"Cliente '{cliente.FirstName} {cliente.LastName}' (ID: {cliente.ClientId}) editado. Email: {cliente.Email ?? "N/A"}, Tel: {cliente.PhoneNumber}";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Clientes", accion, detalle);
        }

        public Client AdjuntarComprobanteConsentimiento(
            int clientId,
            string sourcePath,
            int? currentUserId = null,
            string? currentUserName = null)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                throw new ArgumentException("Debe seleccionar un archivo de consentimiento.");
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("No se encontro el archivo seleccionado.", sourcePath);

            string extension = Path.GetExtension(sourcePath).ToLowerInvariant();
            string[] extensionesPermitidas = [".jpg", ".jpeg", ".png", ".pdf"];
            if (!extensionesPermitidas.Contains(extension))
                throw new InvalidOperationException("Solo se permiten comprobantes JPG, PNG o PDF.");

            var info = new FileInfo(sourcePath);
            const long maxBytes = 10 * 1024 * 1024;
            if (info.Length > maxBytes)
                throw new InvalidOperationException("El comprobante no puede superar los 10 MB.");

            var cliente = _repo.ObtenerPorId(clientId)
                ?? throw new InvalidOperationException("No se encontro el cliente.");

            string root = CrearCarpetaConsentimiento(clientId);
            string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
            string destinationPath = Path.Combine(root, fileName);
            File.Copy(sourcePath, destinationPath, overwrite: false);

            cliente.InformedConsentSigned = true;
            cliente.ConsentStatus = "Firmado";
            cliente.ConsentSignedAt = DateTime.Now;
            cliente.ConsentDocumentPath = destinationPath;

            _repo.Guardar(cliente);
            OnClientesChanged?.Invoke();

            _auditService.RegistrarLog(
                currentUserId,
                currentUserName ?? "Sistema",
                "Clientes",
                "ADJUNTAR CONSENTIMIENTO",
                $"Comprobante de consentimiento adjuntado para ClienteID {clientId}");

            return cliente;
        }

        private static string CrearCarpetaConsentimiento(int clientId)
        {
            string[] bases =
            [
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            ];

            foreach (string basePath in bases.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                string path = Path.Combine(basePath, "AMELIA", "Consentimientos", clientId.ToString());
                try
                {
                    Directory.CreateDirectory(path);
                    return path;
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }
            }

            throw new InvalidOperationException("No se pudo crear la carpeta para guardar el comprobante.");
        }

        private static void ValidarFormato(Client cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.FirstName) || !Validaciones.EsNombreValido(cliente.FirstName))
                throw new ArgumentException(Validaciones.MensajeNombreInvalido("El nombre"));
            if (string.IsNullOrWhiteSpace(cliente.LastName) || !Validaciones.EsNombreValido(cliente.LastName))
                throw new ArgumentException(Validaciones.MensajeNombreInvalido("El apellido"));
            if (string.IsNullOrWhiteSpace(cliente.PhoneNumber) || !Validaciones.EsTelefonoValido(cliente.PhoneNumber))
                throw new ArgumentException(Validaciones.MensajeTelefonoInvalido());
            if (!string.IsNullOrWhiteSpace(cliente.Email) && !Validaciones.EsEmailValido(cliente.Email))
                throw new ArgumentException(Validaciones.MensajeEmailInvalido());
            if (string.IsNullOrWhiteSpace(cliente.DNI))
                throw new ArgumentException("El DNI es obligatorio.");
            if (!Validaciones.EsDNIArgentinaValido(cliente.DNI))
                throw new ArgumentException(Validaciones.MensajeDNIInvalido());
        }

        private void ValidarDuplicados(Client cliente)
        {
            var mismoNombre = _repo.BuscarPorNombreCompleto(cliente.FirstName, cliente.LastName, cliente.ClientId);
            if (mismoNombre != null)
            {
                string sufijo = mismoNombre.IsActive
                    ? ""
                    : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                throw new InvalidOperationException(
                    $"Ya existe un cliente registrado como '{cliente.FirstName} {cliente.LastName}'.{sufijo}");
            }

            if (!string.IsNullOrWhiteSpace(cliente.Email))
            {
                var mismoEmail = _repo.BuscarPorEmail(cliente.Email, cliente.ClientId);
                if (mismoEmail != null)
                {
                    string sufijo = mismoEmail.IsActive
                        ? ""
                        : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                    throw new InvalidOperationException(
                        $"El correo '{cliente.Email}' ya está registrado.{sufijo}");
                }
            }

            if (!string.IsNullOrWhiteSpace(cliente.DNI))
            {
                var mismoDni = _repo.BuscarPorDNI(cliente.DNI, cliente.ClientId);
                if (mismoDni != null)
                {
                    string sufijo = mismoDni.IsActive
                        ? ""
                        : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                    throw new InvalidOperationException(
                        $"El DNI '{cliente.DNI}' ya está registrado.{sufijo}");
                }
            }
        }

        // ── Cambiar Estado (solo toggle activo/inactivo, NUNCA elimina) ──────

        public void CambiarEstado(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var cliente = _repo.ObtenerPorId(id);
            if (cliente == null) return;

            if (cliente.IsActive && _repo.TieneReservasActivas(id))
                throw new InvalidOperationException(
                    $"No se puede desactivar a '{cliente.FirstName} {cliente.LastName}' porque tiene citas pendientes o confirmadas.\n" +
                    "Primero cancele o complete las citas activas.");

            cliente.IsActive = !cliente.IsActive;
            _repo.Guardar(cliente);
            OnClientesChanged?.Invoke();

            string nuevoEstado = cliente.IsActive ? "activado" : "desactivado";
            string detalle = $"Cliente '{cliente.FirstName} {cliente.LastName}' (ID: {id}) {nuevoEstado}";
            if (!string.IsNullOrEmpty(cliente.Email)) detalle += $", Email: {cliente.Email}";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Clientes", "CAMBIAR ESTADO", detalle);
        }

        // ── Eliminar permanente (bloquea si tiene actividad) ─────────────────

        public void EliminarDefinitivo(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var cliente = _repo.ObtenerPorId(id);
            if (cliente == null) return;

            if (_repo.TieneActividad(id))
                throw new InvalidOperationException(
                    $"No se puede eliminar a '{cliente.FirstName} {cliente.LastName}' porque tiene reservas o ventas asociadas.\n" +
                    "Use 'Desactivar' para ocultar el registro sin perder el historial.");

            string detalle = $"Cliente '{cliente.FirstName} {cliente.LastName}' (ID: {id}) eliminado permanentemente";
            if (!string.IsNullOrEmpty(cliente.Email)) detalle += $", Email: {cliente.Email}";
            if (!string.IsNullOrEmpty(cliente.PhoneNumber)) detalle += $", Tel: {cliente.PhoneNumber}";

            _repo.EliminarFisico(id);
            OnClientesChanged?.Invoke();

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Clientes", "ELIMINAR", detalle);
        }
    }
}
