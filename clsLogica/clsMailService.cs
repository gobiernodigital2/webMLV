using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsLogica
{
    public class clsMailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _fromEmail;
        private readonly string _fromPassword;

        // Aquí inyectarías la configuración, por ejemplo, desde appsettings.json
        //public clsMailService(string smtpServer, int smtpPort, string fromEmail, string fromPassword)
        //{
        //    _smtpServer = smtpServer;
        //    _smtpPort = smtpPort;
        //    _fromEmail = fromEmail;
        //    _fromPassword = fromPassword;
        //}

        public clsMailService()
        {
            _smtpServer = "mail.munilavictoria.gob.pe";
            _smtpPort = 465; // Input: 993 - Output: 465
            _fromEmail = "admsistemabolsaempleo@munilavictoria.gob.pe";
            _fromPassword = "4dms1st3m4**2025$$";
        }

        public async Task SendEmailAsync(string prmToName, string prmToEmail, string prmSubject, string prmBody)
        {
            // admsistemabolsaempleo@munilavictoria.gob.pe    ----------- 4dms1st3m4**2025$$
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Bolsa de Trabajo de la Municipalidad de la Victoria", "admsistemabolsaempleo@munilavictoria.gob.pe"));
            email.To.Add(new MailboxAddress(prmToName, prmToEmail));
            email.Subject = prmSubject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = prmBody
            };

            using (var client = new SmtpClient())
            {
                try
                {
                    await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_fromEmail, _fromPassword);
                    await client.SendAsync(email);
                    await client.DisconnectAsync(true);
                }
                catch (System.Exception ex)
                {
                    // Manejar la excepción, registrar el error, etc.
                    // Es crucial para la depuración y para evitar que la aplicación falle.
                    throw new System.Exception("Error al enviar el correo.", ex);
                }
            }
        }

    }
}
