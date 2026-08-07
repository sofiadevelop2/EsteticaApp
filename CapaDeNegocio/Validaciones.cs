using System.Text.RegularExpressions;

namespace CapaDeNegocio
{
    /// <summary>
    /// Helpers de validación de formato para campos comunes en todos los ABM.
    /// </summary>
    public static class Validaciones
    {
        // Acepta letras (incluyendo acentos y ñ), espacios, apóstrofes y guiones
        private static readonly Regex _regexNombre = new Regex(
            @"^[a-zA-ZáéíóúÁÉÍÓÚàèìòùÀÈÌÒÙäëïöüÄËÏÖÜñÑüÜ\s'\-]+$",
            RegexOptions.Compiled);

        // Email básico: algo@algo.algo
        private static readonly Regex _regexEmail = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled);

        // Solo dígitos (y opcionalmente +, espacios, guiones, paréntesis)
        private static readonly Regex _regexTelefonoPermitidos = new Regex(
            @"^[\d\s\+\-\(\)]+$",
            RegexOptions.Compiled);

        // DNI Argentina: 7 u 8 dígitos (puede tener puntos como separador)
        private static readonly Regex _regexDNIArgentina = new Regex(
            @"^\d{7,8}$",
            RegexOptions.Compiled);

        // ── Nombre / Apellido ────────────────────────────────────────────────

        /// <summary>Valida que el nombre solo contenga letras y caracteres permitidos (sin números).</summary>
        public static bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            return _regexNombre.IsMatch(nombre.Trim());
        }

        /// <summary>Mensaje de error para nombre inválido.</summary>
        public static string MensajeNombreInvalido(string campo = "El nombre")
            => $"{campo} solo puede contener letras. No se permiten números ni caracteres especiales.";

        // ── Email ────────────────────────────────────────────────────────────

        /// <summary>Valida formato básico de email (requiere @).</summary>
        public static bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return _regexEmail.IsMatch(email.Trim());
        }

        /// <summary>Mensaje de error para email inválido.</summary>
        public static string MensajeEmailInvalido()
            => "El correo electrónico debe tener formato válido (ej: nombre@dominio.com).";

        // ── Teléfono ─────────────────────────────────────────────────────────

        /// <summary>Valida que el teléfono solo contenga dígitos y separadores permitidos, y al menos 7 dígitos.</summary>
        public static bool EsTelefonoValido(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono)) return false;
            if (!_regexTelefonoPermitidos.IsMatch(telefono.Trim())) return false;
            // Al menos 7 dígitos
            int digitCount = telefono.Count(char.IsDigit);
            return digitCount >= 7;
        }

        /// <summary>Mensaje de error para teléfono inválido.</summary>
        public static string MensajeTelefonoInvalido()
            => "El teléfono debe contener solo números (mínimo 7 dígitos). Puede incluir +, - y espacios.";

        // ── DNI Argentina ────────────────────────────────────────────────────

        /// <summary>Valida DNI argentino: 7 u 8 dígitos (sin puntos ni espacios).</summary>
        public static bool EsDNIArgentinaValido(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni)) return false;
            // Normalizar: quitar puntos y espacios
            string normalizado = dni.Replace(".", "").Replace(" ", "").Trim();
            return _regexDNIArgentina.IsMatch(normalizado);
        }

        /// <summary>Normaliza DNI quitando puntos y espacios.</summary>
        public static string NormalizarDNI(string dni)
            => dni?.Replace(".", "").Replace(" ", "").Trim() ?? "";

        /// <summary>Mensaje de error para DNI inválido.</summary>
        public static string MensajeDNIInvalido()
            => "El DNI debe contener 7 u 8 dígitos numéricos (ej: 12345678).";

        // ── Matrícula ────────────────────────────────────────────────────────

        /// <summary>Valida que la matrícula tenga al menos 4 caracteres alfanuméricos.</summary>
        public static bool EsMatriculaValida(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula)) return false;
            return matricula.Trim().Length >= 3;
        }

        /// <summary>Mensaje de error para matrícula inválida.</summary>
        public static string MensajeMatriculaInvalida()
            => "La matrícula debe tener al menos 3 caracteres.";
    }
}
