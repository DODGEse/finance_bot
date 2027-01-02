using System.Runtime.CompilerServices;
using FinanceBot.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using MySqlConnector;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using FinanceBot.CommandHandler;


namespace FinanceBot
{
    public class Program
    {
        private static DatabaseService _dbService = null!;
        async public static Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string botToken = config["BotToken"]!;
            var botClient = new TelegramBotClient(botToken);
            var cts = new CancellationTokenSource();
            _dbService = new DatabaseService(config["ConnectionString"]!);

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
            if (update.Message is not { Text: { } messageText } message) return;
            long chatID = message.Chat.Id;
            string? username = message.From?.Username;
            CommandHandler.CommandHandler commandHandler = new CommandHandler.CommandHandler();
            Console.WriteLine($"Получено сообщение {messageText} от {username ?? "пользователя"} (chatID: {chatID})");

            switch (messageText)
            {
                case "/start":
                    await commandHandler.OnStartAsync(telegramBot, _dbService, chatID, username, cancellationToken);
                    break;
                case "+ Доход":
                    await commandHandler.OnIncomeAsync(telegramBot, _dbService, chatID, username, cancellationToken);
                    break;
                case "+ Расход":
                    await commandHandler.OnExpenseAsync(telegramBot, _dbService, chatID, username, cancellationToken);
                    break;
                case "Показать баланс":
                    await commandHandler.OnCheckAccountBalanceAsync(telegramBot, _dbService, chatID, cancellationToken);
                    break;
            }
        }

        static Task ErrorUpdateAsync(ITelegramBotClient telegramBot, Exception exception, CancellationToken cancellationToken)
        {
            System.Console.WriteLine($"Ошибка TG API: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}
