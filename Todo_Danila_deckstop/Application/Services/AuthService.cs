using TodoApp.Application.Abstractions;
using TodoApp.Application.Exceptions;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Services;

/// <summary>
/// Регистрация и вход пользователей: проверки логина и пароля, хеширование, выдача сущности пользователя.
/// </summary>
public class AuthService
{
    private const int MinLoginLength = 3;
    private const int MaxLoginLength = 50;
    private const int MinPasswordLength = 6;

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public AuthService(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    /// <summary>
    /// Зарегистрировать пользователя и вернуть созданную запись.
    /// </summary>
    /// <exception cref="ValidationException">
    /// Логин короче 3 или длиннее 50 символов, содержит пробелы, уже занят,
    /// либо пароль короче 6 символов.
    /// </exception>
    public User Register(string? login, string? password)
    {
        login = (login ?? string.Empty).Trim();

        if (login.Length < MinLoginLength || login.Length > MaxLoginLength)
        {
            throw new ValidationException($"Логин должен быть от {MinLoginLength} до {MaxLoginLength} символов.");
        }

        if (login.Any(char.IsWhiteSpace))
        {
            throw new ValidationException("Логин не должен содержать пробелы.");
        }

        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
        {
            throw new ValidationException($"Пароль должен быть не короче {MinPasswordLength} символов.");
        }

        if (_users.LoginExists(login))
        {
            throw new ValidationException("Пользователь с таким логином уже существует.");
        }

        var user = new User
        {
            Login = login,
            PasswordHash = _hasher.Hash(password),
            IsAdmin = false,
            CreatedAt = DateTime.Now
        };

        user.Id = _users.Add(user);
        return user;
    }

    /// <summary>
    /// Проверить логин и пароль и вернуть пользователя.
    /// </summary>
    /// <exception cref="AuthException">Пользователь не найден или пароль не подходит.</exception>
    public User Login(string? login, string? password)
    {
        User? user = _users.FindByLogin((login ?? string.Empty).Trim());

        if (user is null || !_hasher.Verify(password ?? string.Empty, user.PasswordHash))
        {
            throw new AuthException("Неверный логин или пароль.");
        }

        return user;
    }
}
