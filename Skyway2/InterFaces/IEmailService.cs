using Skyway2.Dtos;

namespace Skyway2.Services;

public interface IEmailService
{
    Task SendWelcomeEmail(string email);

    Task SendTicketEmail(string email, TicketDto ticket);
}