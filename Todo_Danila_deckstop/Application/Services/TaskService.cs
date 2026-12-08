using TodoApp.Application.Exceptions;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Services;

public class TaskService
{
    private const int MaxHeaderLength = 100;
    private const int MaxBodyLength = 2000;

    private readonly ITaskRepository _tasks;

    public TaskService(ITaskRepository tasks)
    {
        _tasks = tasks;
    }

    public IReadOnlyList<TodoTask> GetTasks(int ownerId)
    {
        return _tasks.GetByOwner(ownerId);
    }

    public IReadOnlyList<TodoTask> GetAllTasks()
    {
        return _tasks.GetAll();
    }

    public TodoTask Get(int id, int ownerId)
    {
        return GetOwnedTask(id, ownerId);
    }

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

    public void Update(int id, int ownerId, string? header, string? bodyText, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, ownerId);
        task.Header = NormalizeHeader(header);
        task.BodyText = NormalizeBody(bodyText);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

    public void SetDone(int id, int ownerId, bool isDone)
    {
        TodoTask task = GetOwnedTask(id, ownerId);
        task.IsDone = isDone;
        _tasks.Update(task);
    }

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
