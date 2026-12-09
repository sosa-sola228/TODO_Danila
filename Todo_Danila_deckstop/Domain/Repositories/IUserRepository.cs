using TodoApp.Domain.Entities;

namespace TodoApp.Domain.Repositories;

/// <summary>
/// Хранилище пользователей. Слой Domain описывает контракт, реализация живёт в Infrastructure.
/// </summary>
public interface IUserRepository
{
    /// <summary>Найти пользователя по логину или вернуть <c>null</c>.</summary>
    User? FindByLogin(string login);

    /// <summary>Найти пользователя по идентификатору или вернуть <c>null</c>.</summary>
    User? FindById(int id);

    /// <summary>Проверить, занят ли логин.</summary>
    bool LoginExists(string login);

    /// <summary>Добавить пользователя и вернуть его новый идентификатор.</summary>
    int Add(User user);
}
