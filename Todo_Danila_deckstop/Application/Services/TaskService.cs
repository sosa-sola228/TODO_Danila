using TodoApp.Application.Exceptions;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Services;

/// <summary>
/// Бизнес-логика работы с задачами: проверки, права владельца и обращение к репозиторию.
/// </summary>
public class TaskService
{
    private const int MaxHeaderLength = 100;
    private const int MaxBodyLength = 2000;

    private readonly ITaskRepository _tasks;

    public TaskService(ITaskRepository tasks)
    {
        _tasks = tasks;
    }

    /// <summary>Вернуть задачи пользователя, новые сверху.</summary>
    public IReadOnlyList<TodoTask> GetTasks(int ownerId)
    {
        return _tasks.GetByOwner(ownerId);
    }

    /// <summary>Вернуть все задачи из хранилища.</summary>
    public IReadOnlyList<TodoTask> GetAllTasks()
    {
        return _tasks.GetAll();
    }

    /// <summary>
    /// Вернуть задачу пользователя.
    /// </summary>
    /// <exception cref="NotFoundException">Задачи нет или она принадлежит другому пользователю.</exception>
    public TodoTask Get(int id, int ownerId)
    {
        return GetOwnedTask(id, ownerId);
    }

    /// <summary>
    /// Создать задачу и вернуть её с заполненным идентификатором.
    /// </summary>
    /// <exception cref="ValidationException">Название пустое или длиннее 100 символов, описание длиннее 2000 символов.</exception>
    public TodoTask Create(int ownerId, string? header, string? bodyText)
    {
        var task = new TodoTask
        {
            OwnerId = ownerId,
            Header = NormalizeHeader(header),
            BodyText = NormalizeBody(bodyText),
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        task.Id = _tasks.Add(task);
        return task;
    }

    /// <summary>
    /// Изменить задачу пользователя.
    /// </summary>
    /// <exception cref="NotFoundException">Задачи нет или она принадлежит другому пользователю.</exception>
    /// <exception cref="ValidationException">Название или описание не проходят проверку длины.</exception>
    public void Update(int id, int ownerId, string? header, string? bodyText, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, ownerId);
        task.Header = NormalizeHeader(header);
        task.BodyText = NormalizeBody(bodyText);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

    /// <summary>
    /// Отметить задачу выполненной или вернуть её в работу.
    /// </summary>
    /// <exception cref="NotFoundException">Задачи нет или она принадлежит другому пользователю.</exception>
    public void SetDone(int id, int ownerId, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, ownerId);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

    /// <summary>
    /// Удалить задачу пользователя.
    /// </summary>
    /// <exception cref="NotFoundException">Задачи нет или она принадлежит другому пользователю.</exception>
    public void Delete(int id, int ownerId)
    {
        if (!_tasks.Delete(id, ownerId))
        {
            throw new NotFoundException("Задача не найдена.");
        }
    }

    private TodoTask GetOwnedTask(int id, int ownerId)
    {
        TodoTask? task = _tasks.FindById(id);

        if (task is null || task.OwnerId != ownerId)
        {
            throw new NotFoundException("Задача не найдена.");
        }

        return task;
    }

    private static string NormalizeHeader(string? header)
    {
        header = (header ?? string.Empty).Trim();

        if (header.Length == 0)
        {
            throw new ValidationException("Название задачи не может быть пустым.");
        }

        if (header.Length > MaxHeaderLength)
        {
            throw new ValidationException($"Название задачи не должно превышать {MaxHeaderLength} символов.");
        }

        return header;
    }

    private static string NormalizeBody(string? bodyText)
    {
        bodyText = (bodyText ?? string.Empty).Trim();

        if (bodyText.Length > MaxBodyLength)
        {
            throw new ValidationException($"Описание не должно превышать {MaxBodyLength} символов.");
        }

        return bodyText;
    }
}
