using CapaEntidad.Config;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CapaDeNegocio.Services
{
    public class WhatsAppService
    {
        private readonly HttpClient _http;

        public WhatsAppService()
        {
            _http = new HttpClient();
        }

        public async Task<bool> EnviarRecordatorioAsync(
            string telefono,
            string nombreCliente,
            string nombreServicio,
            DateTime fechaTurno)
        {
            var config = ConfigManager.Load();

            if (!config.WhatsAppActivo ||
                string.IsNullOrEmpty(config.WhatsAppToken) ||
                string.IsNullOrEmpty(config.WhatsAppPhoneId))
                return false;

            // Limpiar teléfono — Meta necesita formato internacional sin + ni espacios
            string telefonoLimpio = LimpiarTelefono(telefono);
            if (string.IsNullOrEmpty(telefonoLimpio)) return false;

            string mensaje = $"Hola {nombreCliente}\n\n" +
                           $"Te recordamos tu turno de *{nombreServicio}* " +
                           $"mañana *{fechaTurno:dddd dd/MM}* a las *{fechaTurno:HH:mm}*.\n\n" +
                           $"Si necesitás cancelar o reprogramar, comunicate con nosotros.\n\n" +
                           $"¡Te esperamos!\n" +
                           $"_{config.NombreNegocio}_";

            var url = $"https://graph.facebook.com/v18.0/{config.WhatsAppPhoneId}/messages";

            var body = new
            {
                messaging_product = "whatsapp",
                to = telefonoLimpio,
                type = "text",
                text = new { body = mensaje }
            };

            var json    = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.WhatsAppToken}");

            try
            {
                var response = await _http.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private static string LimpiarTelefono(string telefono)
        {
            if (string.IsNullOrEmpty(telefono)) return "";

            // Quitar todo excepto dígitos
            var solo = System.Text.RegularExpressions.Regex.Replace(telefono, @"\D", "");

            // Si empieza con 0, reemplazar por código Argentina 54
            if (solo.StartsWith("0")) solo = "54" + solo.Substring(1);

            // Si no tiene código de país, asumir Argentina
            if (solo.Length <= 10) solo = "54" + solo;

            // Quitar el 15 de celular argentino si lo tiene
            // Ej: 5411 15 XXXX-XXXX → 5411 XXXX-XXXX
            if (solo.Length == 13 && solo.StartsWith("5411"))
                solo = "5411" + solo.Substring(6);

            return solo;
        }
    }
}
