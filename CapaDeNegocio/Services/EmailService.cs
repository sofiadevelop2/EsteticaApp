using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Configuration;

namespace CapaDeNegocio
{
    public class EmailService
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _user;
        private readonly string _pass;
        private readonly string _from;

        public EmailService(string host, int port, string user, string pass, string from, ILogger<EmailService> logger)
        {
            _host = host;
            _port = port;
            _user = user;
            _pass = pass;
            _from = from;
        }

        // ESTE ES EL MÉTODO QUE FALTABA
        public async Task EnviarCorreoAsync(string destino, string asunto, string cuerpo)
        {
            using (var client = new SmtpClient(_host, _port))
            {
                client.Credentials = new NetworkCredential(_user, _pass);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;

                var mail = new MailMessage(_from, destino, asunto, cuerpo)
                {
                    IsBodyHtml = true
                };

                await client.SendMailAsync(mail);
            }
        }
    }
}