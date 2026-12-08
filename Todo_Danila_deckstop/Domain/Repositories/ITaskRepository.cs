using TodoApp.Domain.Entities;

namespace TodoApp.Domain.Repositories;

public interface ITaskRepository
{
    IReadOnlyList<TodoTask> GetByOwner(int ownerId);

    IReadOnlyList<TodoTask> GetAll();

    TodoTask? FindById(int id);

    int Add(TodoTask task);

    void Update(TodoTask task);

    bool Delete(int id, int ownerId);
}
