using Microsoft.Extensions.Configuration;
using MySqlConnector;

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


        }
    }
}
