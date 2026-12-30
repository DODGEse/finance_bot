using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Types;


namespace FinanceBot
{
    public class Program
    {
        async public static Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            try
            {
                string connectionString = config["ConnectionString"]!;

                await using MySqlConnection connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string operation_type_query = "SELECT operation_type_id AS id, name AS type FROM classificator_operation_types";
                await using MySqlCommand command = new MySqlCommand(operation_type_query, connection);
                await using MySqlDataReader reader = await command.ExecuteReaderAsync();
                
                while (await reader.ReadAsync())
                {
                    int id = reader.GetInt32("id");
                    string type = reader.GetString("type");
                    Console.WriteLine($"ID: {id}, Type: {type}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Error: {ex.Message}");
                return;

            }

            string botToken = config["BotToken"]!;
            var botClient = new TelegramBotClient(botToken);
            var cts = new CancellationTokenSource();

            botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                errorHandler: ErrorUpdateAsync,
                cancellationToken: cts.Token
            );

            var me = await botClient.GetMe();
            Console.WriteLine($"Бот {me.Username} Запущен. Нажмите Enter для остановки...");
            Console.ReadLine();
            cts.Cancel();

        }

        static async Task HandleUpdateAsync(ITelegramBotClient telegramBot, Update update, CancellationToken cancellationToken)
        {
            if(update.Message is not {Text: { } messageText } message ) return;

            long chatID = message.Chat.Id;
            string? username = message.From?.Username;

            Console.WriteLine($"Получено сообщение {message} от {username ?? "пользователя" } (chatID: {chatID})");

            if(messageText == "/start")
            {
                await telegramBot.SendMessage(
                    chatId: chatID,
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
                    text: $"<b>Привет</b>, {username ?? "<i>друг</i>"}, Я – твой финансовый бот.",
                    cancellationToken: cancellationToken
                );
            }
        }

        static Task ErrorUpdateAsync(ITelegramBotClient telegramBot, Exception exception, CancellationToken cancellationToken)
        {
            System.Console.WriteLine($"Ошибка TG API: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}
