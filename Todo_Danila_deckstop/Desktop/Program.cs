using TodoApp.Application.Security;
using TodoApp.Application.Services;
using TodoApp.Infrastructure.Data;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        AuthService authService;
        TaskService taskService;

        try
        {
            var connectionFactory = new MySqlConnectionFactory(MySqlConnectionFactory.ResolveConnectionString());
            var userRepository = new MySqlUserRepository(connectionFactory);
            var taskRepository = new MySqlTaskRepository(connectionFactory);
            var passwordHasher = new PasswordHasher();

            new DbInitializer(connectionFactory).EnsureCreated();

            authService = new AuthService(userRepository, passwordHasher);
            taskService = new TaskService(taskRepository);

            new DemoDataSeeder(userRepository, taskRepository, DbInitializer.DemoLogin).Seed();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к базе данных taskmanagerdb.\n\n" +
                "Проверьте, что запущен MySQL, и параметры подключения в " +
                "Infrastructure/Data/MySqlConnectionFactory.cs.\n\n" + ex.Message,
                "Список задач",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }

        while (true)
        {
            using var loginForm = new LoginForm(authService);

            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser is null)
            {
                return;
            }

            using var tasksForm = new TasksForm(taskService, loginForm.LoggedInUser);
            System.Windows.Forms.Application.Run(tasksForm);

            if (!tasksForm.LogoutRequested)
            {
                return;
            }
        }
    }
}
