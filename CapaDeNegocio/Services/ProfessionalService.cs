using CapaDeDatos;
using CapaEntidad;
using CapaDeNegocio;

public class ProfessionalService
{
    private readonly ProfessionalRepository _profRepo;
    private readonly ServicioRepository _servRepo;
    public event Action OnProfesionalesChanged;

    public ProfessionalService(ProfessionalRepository profRepo, ServicioRepository servRepo)
    {
        _profRepo = profRepo;
        _servRepo = servRepo;
    }

    public void Guardar(Professional p, List<int> serviceIds)
    {
        // 1. Normalización
        var ti = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
        p.FirstName   = ti.ToTitleCase(p.FirstName?.Trim().ToLower() ?? "");
        p.LastName    = ti.ToTitleCase(p.LastName?.Trim().ToLower() ?? "");
        p.Email       = p.Email?.Trim().ToLower();
        p.PhoneNumber = p.PhoneNumber?.Trim();
        p.DNI         = Validaciones.NormalizarDNI(p.DNI ?? "");
        p.Matricula   = p.Matricula?.Trim().ToUpper();

        // 2. Formato
        ValidarFormato(p);

        // 3. Duplicados
        ValidarDuplicados(p);

        // 4. Desactivación con citas activas
        if (p.ProfessionalId > 0 && !p.IsActive)
        {
            var existente = _profRepo.ObtenerPorId(p.ProfessionalId);
            if (existente != null && existente.IsActive && _profRepo.TieneReservasActivas(p.ProfessionalId))
                throw new InvalidOperationException(
                    $"No se puede desactivar a '{p.FullName}' porque tiene citas pendientes o confirmadas.\n" +
                    "Primero cancele o complete las citas activas.");
        }

        _profRepo.Guardar(p, serviceIds);
        OnProfesionalesChanged?.Invoke();
    }

    private static void ValidarFormato(Professional p)
    {
        if (string.IsNullOrWhiteSpace(p.FirstName) || string.IsNullOrWhiteSpace(p.LastName))
            throw new ArgumentException("Nombre y Apellido son obligatorios.");
        if (string.IsNullOrWhiteSpace(p.DNI))
            throw new ArgumentException("El DNI es obligatorio.");
        if (string.IsNullOrWhiteSpace(p.Matricula))
            throw new ArgumentException("La Matrícula es obligatoria.");
        if (string.IsNullOrWhiteSpace(p.PhoneNumber))
            throw new ArgumentException("El teléfono es obligatorio.");
        if (!Validaciones.EsNombreValido(p.FirstName))
            throw new ArgumentException(Validaciones.MensajeNombreInvalido("El nombre"));
        if (!Validaciones.EsNombreValido(p.LastName))
            throw new ArgumentException(Validaciones.MensajeNombreInvalido("El apellido"));
        if (!Validaciones.EsDNIArgentinaValido(p.DNI))
            throw new ArgumentException(Validaciones.MensajeDNIInvalido());
        if (!Validaciones.EsMatriculaValida(p.Matricula))
            throw new ArgumentException(Validaciones.MensajeMatriculaInvalida());
        if (!Validaciones.EsTelefonoValido(p.PhoneNumber))
            throw new ArgumentException(Validaciones.MensajeTelefonoInvalido());
        if (!string.IsNullOrWhiteSpace(p.Email) && !Validaciones.EsEmailValido(p.Email))
            throw new ArgumentException(Validaciones.MensajeEmailInvalido());
    }

    private void ValidarDuplicados(Professional p)
    {
        var mismoDNI = _profRepo.BuscarPorDNI(p.DNI, p.ProfessionalId);
        if (mismoDNI != null)
        {
            string sufijo = mismoDNI.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
            throw new InvalidOperationException($"Ya existe un profesional con el DNI '{p.DNI}'.{sufijo}");
        }

        var mismaMatricula = _profRepo.BuscarPorMatricula(p.Matricula, p.ProfessionalId);
        if (mismaMatricula != null)
        {
            string sufijo = mismaMatricula.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
            throw new InvalidOperationException($"Ya existe un profesional con la matrícula '{p.Matricula}'.{sufijo}");
        }

        if (!string.IsNullOrWhiteSpace(p.Email))
        {
            var mismoEmail = _profRepo.BuscarPorEmail(p.Email, p.ProfessionalId);
            if (mismoEmail != null)
            {
                string sufijo = mismoEmail.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                throw new InvalidOperationException($"Ya existe un profesional con el email '{p.Email}'.{sufijo}");
            }
        }

        if (!string.IsNullOrWhiteSpace(p.PhoneNumber))
        {
            var mismoTelefono = _profRepo.BuscarPorTelefono(p.PhoneNumber, p.ProfessionalId);
            if (mismoTelefono != null)
                throw new InvalidOperationException($"Ya existe un profesional con el teléfono '{p.PhoneNumber}'.");
        }
    }

    public void EliminarDefinitivo(int id)
    {
        if (_profRepo.TieneActividad(id))
            throw new Exception(
                "No se puede eliminar este profesional porque tiene reservas asociadas.\n" +
                "Use 'Desactivar' para ocultar el registro sin perder el historial.");

        _profRepo.EliminarFisico(id);
        OnProfesionalesChanged?.Invoke();
    }

    public void CambiarEstado(int id)
    {
        var p = _profRepo.ObtenerPorId(id);
        if (p == null) return;

        if (p.IsActive && _profRepo.TieneReservasActivas(id))
            throw new Exception(
                $"No se puede desactivar a '{p.FullName}' porque tiene citas pendientes o confirmadas.\n" +
                "Primero cancele o complete las citas activas.");

        _profRepo.CambiarEstado(id);
        OnProfesionalesChanged?.Invoke();
    }

    public List<Professional> ListarActivos() => _profRepo.ListarActivos();
    public List<Professional> Buscar(string texto, bool inactivos) => _profRepo.Listar(texto, inactivos);
    public Professional? ObtenerPorId(int id) => _profRepo.ObtenerPorId(id);
}
