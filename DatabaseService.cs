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

    public async Task<bool> RegisterUserIfNotExistsAsync(long telegramID, string? username, CancellationToken cancellationToken)
    {
        try
        {
            await using MySqlConnection connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            string checkUserCommand = "SELECT * FROM users WHERE telegram_id = @tgID";
            await using MySqlCommand command = new MySqlCommand(checkUserCommand, connection);
            command.Parameters.AddWithValue("@tgID", telegramID);

            object? result = await command.ExecuteScalarAsync();
            if (result == null)
            {
                    string insertNewUserQuery = "INSERT INTO users (telegram_id, username) VALUES (@tgID, @username); SELECT LAST_INSERT_ID();";
                    await using MySqlCommand insertNewUserCommand = new MySqlCommand(insertNewUserQuery, connection);
                    insertNewUserCommand.Parameters.AddWithValue("@tgID", telegramID);
                    insertNewUserCommand.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                    object? lastUser = await insertNewUserCommand.ExecuteScalarAsync();

                    if(lastUser != null)
                    {
                        string createFirstAccountQuery = "INSERT INTO accounts (user_id, name, balance) VALUES (@user, 'Основной счет', 0)";
                        await using MySqlCommand createFirstAccountCommand = new MySqlCommand(createFirstAccountQuery, connection);
                        createFirstAccountCommand.Parameters.AddWithValue("@user", lastUser);
                        await createFirstAccountCommand.ExecuteNonQueryAsync();
                            
                    }
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Database exception. Message: " + ex.Message);
            return false;
        }
    }

    public async Task CheckAccountBalance()
    {
        
    }

    public async Task AddIncome()
    {
        
    }

    public async Task AddExpense()
    {
        
    }
}