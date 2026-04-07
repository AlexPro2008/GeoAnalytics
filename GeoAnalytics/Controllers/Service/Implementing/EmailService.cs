using GeoAnalytics.Controllers.Service.Contracts;
using MailKit.Net.Smtp;
using MimeKit;
using NetTopologySuite.IO;
using System.Net;


namespace GeoAnalytics.Controllers.Service.Implementing;
public class EmailService : IEmailService
{
    public async Task SendAsync(string to, 
        string subject,
        string message)
    {
        // формирования обьекта для отправки сообщения
        var email = new MimeMessage();

        // формирования отправки от кого и куда
        email.From.Add(new MailboxAddress("App", "oyasko19111974@gmail.com.com"));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;

        // тело
        email.Body = new TextPart("plain")
        {
            Text = message
        };

        // создания клиента
        using var smtp = new SmtpClient();

        // соединяемся
        await smtp.ConnectAsync("smtp.gmail.com",
            587, MailKit.Security.SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync("oyasko19111974@gmail.com", "cgam orrs uklm jnfg");
        // отправляем ресурс
        await smtp.SendAsync(email);
        // очищаем поток
        await smtp.DisconnectAsync(true);
    } // SendAsync

} // EmailService

