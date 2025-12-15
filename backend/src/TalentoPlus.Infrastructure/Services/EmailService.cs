using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using TalentoPlus.Domain.Interfaces.Services;

namespace TalentoPlus.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendWelcomeEmailAsync(string email, string nombre)
        {
            // Para la prueba, solo simula el envío
            Console.WriteLine($"Email enviado a: {email} - Bienvenido {nombre}");
            
            // En producción usarías:
            /*
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("TalentoPlus", "noreply@talentoplus.com"));
            message.To.Add(new MailboxAddress(nombre, email));
            message.Subject = "Bienvenido a TalentoPlus";
            message.Body = new TextPart("plain") { Text = $"Hola {nombre}, tu registro fue exitoso." };

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, false);
            await client.AuthenticateAsync("tu-email", "tu-password");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            */
            
            await Task.CompletedTask;
        }

        public Task SendRegistrationEmailAsync(string toEmail, string employeeName, string temporaryPassword)
        {
            throw new NotImplementedException();
        }
    }
}