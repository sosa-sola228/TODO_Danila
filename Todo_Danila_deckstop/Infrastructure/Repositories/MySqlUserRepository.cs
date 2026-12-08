using MySqlConnector;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class MySqlUserRepository : IUserRepository
{
    private const string SelectColumns = "`user_id`, `login`, `pass_hash`, `is_admin`, `created_at`";

    private readonly MySqlConnectionFactory _factory;

    public MySqlUserRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public User? FindByLogin(string login)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `users` WHERE `login` = @login LIMIT 1",
            connection);
        command.Parameters.AddWithValue("@login", login);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public User? FindById(int id)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `users` WHERE `user_id` = @id LIMIT 1",
            connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public bool LoginExists(string login)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand("SELECT COUNT(*) FROM `users` WHERE `login` = @login", connection);
        command.Parameters.AddWithValue("@login", login);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public int Add(User user)
    {
        using var connection = _factory.Create();
        connection.Open();

        using (var command = new MySqlCommand(
            "INSERT INTO `users` (`login`, `pass_hash`, `is_admin`, `created_at`) " +
            "VALUES (@login, @passHash, @isAdmin, @createdAt)",
            connection))
        {
            command.Parameters.AddWithValue("@login", user.Login);
            command.Parameters.AddWithValue("@passHash", user.PasswordHash);
            command.Parameters.AddWithValue("@isAdmin", user.IsAdmin);
            command.Parameters.AddWithValue("@createdAt", user.CreatedAt);
            command.ExecuteNonQuery();
        }

        using var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    private static User Map(MySqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            IsAdmin = !reader.IsDBNull(3) && reader.GetBoolean(3),
            CreatedAt = reader.IsDBNull(4) ? DateTime.Now : reader.GetDateTime(4)
        };
    }
}
