namespace Skyway2.InterFaces;

public interface ITelegramService
{
    Task SendMessage(string message);
}