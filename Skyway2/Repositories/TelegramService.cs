using System.Net.Http;
using System.Text.Json;
using Skyway2.InterFaces;

namespace Skyway2.Services;

public class TelegramService(
    HttpClient httpClient,
    IConfiguration configuration) : ITelegramService
{
    private readonly string _botToken =
        configuration["Telegram:BotToken"]!;

    private readonly string _chatId =
        configuration["Telegram:ChatId"]!;

    public async Task SendMessage(string message)
    {
        var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";

        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["chat_id"] = _chatId,
            ["text"] = message
        });

        var response = await httpClient.PostAsync(url, content);

        response.EnsureSuccessStatusCode();
    }
}