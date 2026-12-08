using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Services;

public class DemoDataSeeder
{
    private readonly IUserRepository _users;
    private readonly ITaskRepository _tasks;
    private readonly string _demoLogin;

    public DemoDataSeeder(IUserRepository users, ITaskRepository tasks, string demoLogin)
    {
        _users = users;
        _tasks = tasks;
        _demoLogin = demoLogin;
    }

    public void Seed()
    {
        User? user = _users.FindByLogin(_demoLogin);

        if (user is null)
        {
            return;
        }

        if (_tasks.GetByOwner(user.Id).Count > 0)
        {
            return;
        }

        _tasks.Add(new TodoTask
        {
            OwnerId = user.Id,
            Header = "Реализовать слой Domain",
            BodyText = "Сущности User и TodoTask, интерфейсы репозиториев.",
            IsDone = true,
            CreatedAt = DateTime.Now.AddDays(-6)
        });

        _tasks.Add(new TodoTask
        {
            OwnerId = user.Id,
            Header = "Реализовать слой Application",
            BodyText = "Сервисы авторизации и работы с задачами, проверки и исключения.",
            IsDone = true,
            CreatedAt = DateTime.Now.AddDays(-4)
        });

        _tasks.Add(new TodoTask
        {
            OwnerId = user.Id,
            Header = "Подключить MySQL в Infrastructure",
            BodyText = "Репозитории на MySqlConnector, создание базы при первом запуске.",
            IsDone = false,
            CreatedAt = DateTime.Now.AddDays(-2)
        });

        _tasks.Add(new TodoTask
        {
            OwnerId = user.Id,
            Header = "Доделать список задач в WinForms",
            BodyText = "DataGridView, добавление, редактирование, отметка о выполнении, удаление.",
            IsDone = false,
            CreatedAt = DateTime.Now.AddDays(-1)
        });

        _tasks.Add(new TodoTask
        {
            OwnerId = user.Id,
            Header = "Собрать Web-версию на HttpListener",
            BodyText = "CRUD, парсинг JSON, токен-авторизация и проверка в Postman.",
            IsDone = false,
            CreatedAt = DateTime.Now
        });
    }
}
