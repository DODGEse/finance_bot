using System.Runtime.ConstrainedExecution;
using MySqlConnector;
using Telegram.Bot;
namespace FinanceBot.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    private void ShowDatabaseExceptionMessage(Exception exception)
    {
        System.Console.WriteLine($"Database exeption = {exception.Message}");
    }

    public async Task<bool> RegisterUserIfNotExistsAsync(long telegramID, string? username, CancellationToken cancellationToken)
    {
        try
        {
            await using MySqlConnection connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            string checkUserCommand = "SELECT * FROM users WHERE telegram_id = @tgID";
            await using MySqlCommand command = new MySqlCommand(checkUserCommand, connection);
            command.Parameters.AddWithValue("@tgID", telegramID);

            object? result = await command.ExecuteScalarAsync(cancellationToken);
            if (result == null)
            {
                    string insertNewUserQuery = "INSERT INTO users (telegram_id, username) VALUES (@tgID, @username); SELECT LAST_INSERT_ID();";
                    await using MySqlCommand insertNewUserCommand = new MySqlCommand(insertNewUserQuery, connection);
                    insertNewUserCommand.Parameters.AddWithValue("@tgID", telegramID);
                    insertNewUserCommand.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                    object? lastUser = await insertNewUserCommand.ExecuteScalarAsync(cancellationToken);

                    if(lastUser != null)
                    {
                        string createFirstAccountQuery = "INSERT INTO accounts (user_id, name, balance) VALUES (@user, 'Основной счет', 0)";
                        await using MySqlCommand createFirstAccountCommand = new MySqlCommand(createFirstAccountQuery, connection);
                        createFirstAccountCommand.Parameters.AddWithValue("@user", lastUser);
                        await createFirstAccountCommand.ExecuteNonQueryAsync(cancellationToken);
                            
                    }
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            ShowDatabaseExceptionMessage(ex);
            return false;
        }
    }

    public async Task<decimal> CheckAccountBalance(long chatID, CancellationToken cancellationToken)
    {
        try
        {
            await using MySqlConnection connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string userCheckQuery = "SELECT user_id FROM users WHERE telegram_id = @telegram_id";
            await using MySqlCommand userCheckCommand = new MySqlCommand(userCheckQuery, connection);
            userCheckCommand.Parameters.AddWithValue("@telegram_id", chatID);
            object? user = await userCheckCommand.ExecuteScalarAsync(cancellationToken);

            if(user != null)
            {
                string checkBalanceQuery = "SELECT balance FROM accounts WHERE user_id = @user_id";

                await using MySqlCommand checkBalanceCommand = new MySqlCommand(checkBalanceQuery, connection);
                checkBalanceCommand.Parameters.AddWithValue("@user_id", user);
                decimal result = Convert.ToDecimal(await checkBalanceCommand.ExecuteScalarAsync(cancellationToken));
                return result;
            }
            else return 0;
        }
        catch(Exception exception)
        {
            ShowDatabaseExceptionMessage(exception);
            return 0;
        }
    }

    public async Task AddIncome(long chatID, string? username, CancellationToken cancellationToken)
    {
        try
        {
            
        }
        catch(Exception exception)
        {
            ShowDatabaseExceptionMessage(exception);
        }
    }

    public async Task AddExpense(long chatID, string? username, CancellationToken cancellationToken)
    {
        try
        {
            
        }
        catch(Exception exception)
        {
            ShowDatabaseExceptionMessage(exception);
        }
    }
}