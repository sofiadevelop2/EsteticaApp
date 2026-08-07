using CapaDeDatos;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CapaDeNegocio
{
    public class RecuperacionService
    {
        private readonly RecuperacionRepository _recuperacionRepo;
        private readonly UsuarioRepository _userRepo;
        private readonly EmailService _emailService;
        private readonly IAuthService _authService;
        private readonly ILogger<RecuperacionService> _logger;

        public RecuperacionService(
            RecuperacionRepository recuperacionRepo,
            UsuarioRepository userRepo,
            EmailService emailService,
            IAuthService authService,
            string baseUrl,
            ILogger<RecuperacionService> logger)
        {
            _recuperacionRepo = recuperacionRepo;
            _userRepo = userRepo;
            _emailService = emailService;
            _authService = authService;
            _logger = logger;
        }
        public async Task LimpiarTokensExpiradosAsync()
        {
            // Lógica para limpiar tokens viejos
            await Task.Delay(100); // Placeholder
        }
        public async Task<bool> EnviarTokenRecuperacionAsync(string email)
        {
            var user = _userRepo.GetByEmail(email);
            if (user == null) return false;

            // Generar Token numérico de 6 dígitos
            string token = new Random().Next(100000, 999999).ToString();
            DateTime expiracion = DateTime.Now.AddMinutes(15);

            // Guardar token en BD
            _recuperacionRepo.GuardarToken(user.UserId, token, expiracion);

            // Enviar Email
            string asunto = "Recuperación de Contraseña - SpaSystem";
            string cuerpo = $@"
                <h1>Recuperación de Contraseña</h1>
                <p>Hola {user.FirstName},</p>
                <p>Tu código de recuperación es: <strong>{token}</strong></p>
                <p>Este código expira en 15 minutos.</p>";

            try
            {
                await _emailService.EnviarCorreoAsync(email, asunto, cuerpo);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando correo");
                return false;
            }
        }

        public async Task<bool> RestablecerContrasenaAsync(string token, string nuevaPassword)
        {
            // Validar token en BD
            var userId = _recuperacionRepo.ValidarToken(token);
            if (userId == null) return false; // Token inválido o expirado

            // Obtener usuario
            var user = _userRepo.GetById(userId.Value);
            if (user == null) return false;

            // Hashear nueva password
            string nuevoHash = _authService.HashPassword(nuevaPassword);

            // Actualizar usuario
            user.PasswordHash = nuevoHash;
            _userRepo.Update(user);

            // Consumir/Borrar el token usado
            _recuperacionRepo.EliminarToken(token);

            return true;
        }
    }
}