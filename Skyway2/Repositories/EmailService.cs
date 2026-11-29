using System.Globalization;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Skyway2.Dtos;
using Skyway2.Settings;

namespace Skyway2.Services;

public class EmailService(IOptions<EmailSettings> options) : IEmailService
{
    private readonly EmailSettings _settings = options.Value;

    private async Task SendEmail(string to, string subject, string body)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress("SkyWay Airlines", _settings.Email));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        message.Body = new TextPart("html")
        {
            Text = body
        };

        using var client = new SmtpClient();

        await client.ConnectAsync(
            _settings.Host,
            _settings.Port,
            SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(
            _settings.Email,
            _settings.AppPassword);

        await client.SendAsync(new SmtpSendRequest(message));
        await client.DisconnectAsync(true);
    }

    public async Task SendWelcomeEmail(string email)
    {
        var body = """
                   <h2>WelCome To SkyWay AirLine</h2>
                   <p>We are So Happy to being Choosen By you!</p>
                   <p>We Hope that you have a nice experience with us!</p>
                   """;

        await SendEmail(email, "Welcome to SkyWay!", body);
    }

    public async Task SendTicketEmail(string email, TicketDto ticket)
    {
        var body = $"""
                    <h2>بلیت شما صادر شد! 🎫</h2>
                    <p>کد پرواز: {ticket.FlightCode}</p>
                    <p>مبدأ: {ticket.DepartureCity}</p>
                    <p>مقصد: {ticket.DestinationCity}</p>
                    <p>تاریخ پرواز: {ticket.Date:yyyy/MM/dd HH:mm}</p>
                    <p>مبلغ: {ticket.Price:N0}</p>
                    """;

        await SendEmail(email, "بلیت پرواز شما - SkyWay", body);
    }

    public async Task SendLoginNotification(string email, string firstName)
    {
        var now = DateTime.Now;
        var persianCalendar = new PersianCalendar();

        var date = $"{persianCalendar.GetYear(now):0000}/" +
                   $"{persianCalendar.GetMonth(now):00}/" +
                   $"{persianCalendar.GetDayOfMonth(now):00}";

        var time = now.ToString("HH:mm:ss");

        var body = $"""
                    <div style="font-family:Tahoma; direction:rtl; text-align:center;">
                        <h1>SkyWay</h1>
                        <h2>{firstName} عزیز، خوش آمدید.</h2>
                        <p>ساعت ورود: {time}</p>
                        <p>تاریخ ورود: {date}</p>
                    </div>
                    """;

        await SendEmail(email, "ورود موفق به حساب کاربری - SkyWay", body);
    }
}