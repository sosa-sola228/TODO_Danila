using TodoApp.Domain.Entities;

namespace TodoApp.Domain.Repositories;

/// <summary>
/// Хранилище задач. Слой Domain описывает, что нужно уметь, а реализация живёт в Infrastructure.
/// </summary>
public interface ITaskRepository
{
    /// <summary>Вернуть все задачи указанного пользователя, новые сверху.</summary>
    IReadOnlyList<TodoTask> GetByOwner(int ownerId);

    /// <summary>Вернуть все задачи из хранилища независимо от владельца.</summary>
    IReadOnlyList<TodoTask> GetAll();

    /// <summary>Найти задачу по идентификатору или вернуть <c>null</c>, если её нет.</summary>
    TodoTask? FindById(int id);

    /// <summary>Добавить задачу и вернуть её новый идентификатор.</summary>
    int Add(TodoTask task);

    /// <summary>Сохранить изменения существующей задачи.</summary>
    void Update(TodoTask task);

    /// <summary>
    /// Удалить задачу владельца.
    /// Возвращает <c>true</c>, если запись действительно была удалена.
    /// </summary>
    bool Delete(int id, int ownerId);
}
