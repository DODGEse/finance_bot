using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using MySqlConnector;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Types;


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

            try
            {
                connectionString = config["ConnectionString"]!;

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

            Console.WriteLine($"Получено сообщение {messageText} от {username ?? "пользователя" } (chatID: {chatID})");

            if(messageText == "/start")
            {
                try
                {
                    await using MySqlConnection connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync(cancellationToken);

                    string checkUserCommand = "SELECT * FROM users WHERE telegram_id = @tgID";
                    await using MySqlCommand command = new MySqlCommand(checkUserCommand, connection);
                    command.Parameters.AddWithValue("@tgID", chatID);

                    object? result = await command.ExecuteScalarAsync();
                    if (result == null)
                    {
                        string insertNewUserQuery = "INSERT INTO users (telegram_id, username) VALUES (@tgID, @username); SELECT LAST_INSERT_ID();";
                        await using MySqlCommand insertNewUserCommand = new MySqlCommand(insertNewUserQuery, connection);
                        insertNewUserCommand.Parameters.AddWithValue("@tgID", chatID);
                        insertNewUserCommand.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                        object? lastUser = await insertNewUserCommand.ExecuteScalarAsync();

                        if(lastUser != null)
                        {
                            string createFirstAccountQuery = "INSERT INTO accounts (user_id, name, balance) VALUES (@user, 'Основной счет', 0)";
                            await using MySqlCommand createFirstAccountCommand = new MySqlCommand(createFirstAccountQuery, connection);
                            createFirstAccountCommand.Parameters.AddWithValue("@user", lastUser);
                            await createFirstAccountCommand.ExecuteNonQueryAsync();


                            await telegramBot.SendMessage(
                                chatId: chatID,
                                text: "Профиль был успешно создан!",
                                cancellationToken: cancellationToken
                            );
                        }
                        else
                        {
                            System.Console.WriteLine("Insert user exception. lastUser == null");
                            await telegramBot.SendMessage(
                                chatId: chatID,
                                text: "Ошибка при добавлении. Скоро все починим...",
                                cancellationToken: cancellationToken
                            );
                        }
                    }
                    else
                    {
                        await telegramBot.SendMessage(
                            chatId: chatID,
                            text: $"С возвращением, {username}!",
                            cancellationToken: cancellationToken
                        );
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("Database exception. Message: " + ex.Message);
                }
            }
        }

        static Task ErrorUpdateAsync(ITelegramBotClient telegramBot, Exception exception, CancellationToken cancellationToken)
        {
            System.Console.WriteLine($"Ошибка TG API: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}
