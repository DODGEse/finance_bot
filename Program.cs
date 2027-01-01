using FinanceBot.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using MySqlConnector;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;


namespace FinanceBot
{
    public class Program
    {

        private static string connectionString = string.Empty;
        async public static Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
            
            string botToken = config["BotToken"]!;
            var botClient = new TelegramBotClient(botToken);
            var cts = new CancellationTokenSource();
            connectionString = config["ConnectionString"]!;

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
            Console.WriteLine($"Получено сообщение {messageText} от {username ?? "пользователя" } (chatID: {chatID})");

            if(messageText == "/start")
            {
                var dbService = new DatabaseService(connectionString);
                bool result = await dbService.RegisterUserIfNotExistsAsync(chatID, username, cancellationToken);

                if(result == true)
                {
                    await telegramBot.SendMessage(
                        chatId: chatID,
                        text: "Профиль успешно создан!",
                        cancellationToken: cancellationToken
                    );
                }
                else
                {
                    await telegramBot.SendMessage(
                        chatId: chatID,
                        text: $"С возвращением, {username}",
                        cancellationToken: cancellationToken
                    );
                }

                var mainMenu = new ReplyKeyboardMarkup(new[]
                {
                    new KeyboardButton[] {"+ Доход", "+ Расход"},
                    new KeyboardButton[] {"Показать баланс"}
                })
                {
                    ResizeKeyboard = true
                };

                await telegramBot.SendMessage(
                    chatId: chatID,
                    text: "Выберите действие:",
                    cancellationToken: cancellationToken,
                    replyMarkup: mainMenu
                );
            }
            else if(messageText == "+ Доход")
            {
                
            }
            else if(messageText == "+ Расход")
            {
                
            }
            else if(messageText == "Показать баланс")
            {
                var dbService = new DatabaseService(connectionString);
                decimal returnedBalance = await dbService.CheckAccountBalance(chatID, cancellationToken);

                await telegramBot.SendMessage(
                text: $"Ваш баланc = {returnedBalance}",
                cancellationToken: cancellationToken,
                chatId: chatID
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
