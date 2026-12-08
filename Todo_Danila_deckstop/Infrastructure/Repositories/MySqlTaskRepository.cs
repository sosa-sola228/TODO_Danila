using MySqlConnector;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class MySqlTaskRepository : ITaskRepository
{
    private const string SelectColumns = "`task_id`, `owner_id`, `header`, `body_text`, `is_done`, `created_date`";

    private readonly MySqlConnectionFactory _factory;

    public MySqlTaskRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public IReadOnlyList<TodoTask> GetByOwner(int ownerId)
    {
        var result = new List<TodoTask>();

        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `tasks` WHERE `owner_id` = @ownerId " +
            "ORDER BY `created_date` DESC, `task_id` DESC",
            connection);
        command.Parameters.AddWithValue("@ownerId", ownerId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    public IReadOnlyList<TodoTask> GetAll()
    {
        var result = new List<TodoTask>();

        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `tasks` ORDER BY `created_date` DESC, `task_id` DESC",
            connection);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    public TodoTask? FindById(int id)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            $"SELECT {SelectColumns} FROM `tasks` WHERE `task_id` = @id LIMIT 1",
            connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Add(TodoTask task)
    {
        using var connection = _factory.Create();
        connection.Open();

        using (var command = new MySqlCommand(
            "INSERT INTO `tasks` (`owner_id`, `header`, `body_text`, `is_done`, `created_date`) " +
            "VALUES (@ownerId, @header, @bodyText, @isDone, @createdDate)",
            connection))
        {
            command.Parameters.AddWithValue("@ownerId", task.OwnerId);
            command.Parameters.AddWithValue("@header", task.Header);
            command.Parameters.AddWithValue("@bodyText", task.BodyText);
            command.Parameters.AddWithValue("@isDone", task.IsDone);
            command.Parameters.AddWithValue("@createdDate", task.CreatedAt);
            command.ExecuteNonQuery();
        }

        using var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    public void Update(TodoTask task)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            "UPDATE `tasks` SET `header` = @header, `body_text` = @bodyText, `is_done` = @isDone " +
            "WHERE `task_id` = @id AND `owner_id` = @ownerId",
            connection);
        command.Parameters.AddWithValue("@header", task.Header);
        command.Parameters.AddWithValue("@bodyText", task.BodyText);
        command.Parameters.AddWithValue("@isDone", task.IsDone);
        command.Parameters.AddWithValue("@id", task.Id);
        command.Parameters.AddWithValue("@ownerId", task.OwnerId);
        command.ExecuteNonQuery();
    }

    public bool Delete(int id, int ownerId)
    {
        using var connection = _factory.Create();
        connection.Open();

        using var command = new MySqlCommand(
            "DELETE FROM `tasks` WHERE `task_id` = @id AND `owner_id` = @ownerId",
            connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@ownerId", ownerId);

        return command.ExecuteNonQuery() > 0;
    }

    private static TodoTask Map(MySqlDataReader reader)
    {
        return new TodoTask
        {
            Id = reader.GetInt32(0),
            OwnerId = reader.GetInt32(1),
            Header = reader.GetString(2),
            BodyText = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
            IsDone = !reader.IsDBNull(4) && reader.GetBoolean(4),
            CreatedAt = reader.IsDBNull(5) ? DateTime.Now : reader.GetDateTime(5)
        };
    }
}
