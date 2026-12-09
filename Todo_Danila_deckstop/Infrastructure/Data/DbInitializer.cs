using MySqlConnector;

namespace TodoApp.Infrastructure.Data;

public class DbInitializer
{
    public const string DemoLogin = "demo";

    // PBKDF2-хеш пароля "demo123" (100000 итераций, SHA-256, соль 16 байт).
    public const string DemoPasswordHash =
        "100000.dE5ET3Z60LDxyvihCld6PA==.RU8fPOlw1g53wCmg0NXGX/2KfmjWQl7GFOYhyI20b8w=";

    private readonly MySqlConnectionFactory _factory;

    public DbInitializer(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public void EnsureCreated()
    {
        var builder = new MySqlConnectionStringBuilder(_factory.ConnectionString);
        string database = builder.Database;

        if (string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException("В строке подключения не указана база данных.");
        }

        if (database.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
        {
            throw new InvalidOperationException("Недопустимое имя базы данных.");
        }

        builder.Database = string.Empty;

        using (var connection = new MySqlConnection(builder.ConnectionString))
        {
            connection.Open();
            Execute(
                connection,
                $"CREATE DATABASE IF NOT EXISTS `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;");
        }

        using (var connection = _factory.Create())
        {
            connection.Open();

            Execute(
                connection,
                """
                CREATE TABLE IF NOT EXISTS `users` (
                    `user_id` INT NOT NULL AUTO_INCREMENT,
                    `login` VARCHAR(50) NOT NULL,
                    `pass_hash` VARCHAR(255) NOT NULL,
                    `is_admin` TINYINT(1) DEFAULT '0',
                    `created_at` DATETIME DEFAULT CURRENT_TIMESTAMP,
                    PRIMARY KEY (`user_id`),
                    UNIQUE KEY `login` (`login`)
                ) ENGINE=InnoDB;
                """);

            Execute(
                connection,
                """
                CREATE TABLE IF NOT EXISTS `tasks` (
                    `task_id` INT NOT NULL AUTO_INCREMENT,
                    `header` VARCHAR(100) NOT NULL,
                    `body_text` TEXT,
                    `is_done` TINYINT(1) NOT NULL DEFAULT '0',
                    `created_date` DATETIME DEFAULT CURRENT_TIMESTAMP,
                    `owner_id` INT NOT NULL,
                    PRIMARY KEY (`task_id`),
                    KEY `fk_user_task` (`owner_id`),
                    CONSTRAINT `fk_user_task` FOREIGN KEY (`owner_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
                ) ENGINE=InnoDB;
                """);

            EnsureColumn(
                connection,
                database,
                "tasks",
                "is_done",
                "ALTER TABLE `tasks` ADD COLUMN `is_done` TINYINT(1) NOT NULL DEFAULT '0' AFTER `body_text`;");

            EnsureIndex(
                connection,
                database,
                "tasks",
                "idx_tasks_owner_done",
                "CREATE INDEX `idx_tasks_owner_done` ON `tasks` (`owner_id`, `is_done`);");

            EnsureIndex(
                connection,
                database,
                "tasks",
                "idx_tasks_owner_created",
                "CREATE INDEX `idx_tasks_owner_created` ON `tasks` (`owner_id`, `created_date`);");

            using var demoUser = new MySqlCommand(
                "INSERT IGNORE INTO `users` (`login`, `pass_hash`, `is_admin`, `created_at`) " +
                "VALUES (@login, @passHash, 0, NOW())",
                connection);
            demoUser.Parameters.AddWithValue("@login", DemoLogin);
            demoUser.Parameters.AddWithValue("@passHash", DemoPasswordHash);
            demoUser.ExecuteNonQuery();
        }
    }

    private static void EnsureColumn(
        MySqlConnection connection,
        string database,
        string table,
        string column,
        string alterSql)
    {
        using var check = new MySqlCommand(
            "SELECT COUNT(*) FROM `information_schema`.`COLUMNS` " +
            "WHERE `TABLE_SCHEMA` = @database AND `TABLE_NAME` = @table AND `COLUMN_NAME` = @column",
            connection);
        check.Parameters.AddWithValue("@database", database);
        check.Parameters.AddWithValue("@table", table);
        check.Parameters.AddWithValue("@column", column);

        if (Convert.ToInt32(check.ExecuteScalar()) == 0)
        {
            Execute(connection, alterSql);
        }
    }

    private static void EnsureIndex(
        MySqlConnection connection,
        string database,
        string table,
        string index,
        string createSql)
    {
        using var check = new MySqlCommand(
            "SELECT COUNT(*) FROM `information_schema`.`STATISTICS` " +
            "WHERE `TABLE_SCHEMA` = @database AND `TABLE_NAME` = @table AND `INDEX_NAME` = @index",
            connection);
        check.Parameters.AddWithValue("@database", database);
        check.Parameters.AddWithValue("@table", table);
        check.Parameters.AddWithValue("@index", index);

        if (Convert.ToInt32(check.ExecuteScalar()) == 0)
        {
            Execute(connection, createSql);
        }
    }

    private static void Execute(MySqlConnection connection, string sql)
    {
        using var command = new MySqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}
