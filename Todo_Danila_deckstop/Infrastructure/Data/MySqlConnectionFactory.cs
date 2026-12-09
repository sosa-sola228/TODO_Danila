using MySqlConnector;

namespace TodoApp.Infrastructure.Data;

public class MySqlConnectionFactory
{
    public const string ConnectionStringVariable = "TODOAPP_DB_CONNECTION";

    public const string DefaultConnectionString =
        "Server=localhost;Port=3306;User ID=root;Password=root;Database=taskmanagerdb;" +
        "CharacterSet=utf8mb4;AllowPublicKeyRetrieval=true;SslMode=Preferred;";

    public static string ResolveConnectionString()
    {
        string? fromEnvironment = Environment.GetEnvironmentVariable(ConnectionStringVariable);

        return string.IsNullOrWhiteSpace(fromEnvironment) ? DefaultConnectionString : fromEnvironment;
    }

    public MySqlConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Строка подключения не может быть пустой.", nameof(connectionString));
        }

        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public MySqlConnection Create()
    {
        return new MySqlConnection(ConnectionString);
    }
}
