namespace TodoApp.Domain.Entities;

/// <summary>
/// Пользователь приложения: хранит логин, хеш пароля и признак администратора.
/// </summary>
public class User
{
    /// <summary>Уникальный идентификатор пользователя в базе данных.</summary>
    public int Id { get; set; }

    /// <summary>Логин, по которому пользователь входит в приложение.</summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>Хеш пароля в формате <c>итерации.соль.хеш</c>; сам пароль не хранится.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Признак администратора: такие пользователи видят отметку о правах в интерфейсе.</summary>
    public bool IsAdmin { get; set; }

    /// <summary>Дата и время регистрации.</summary>
    public DateTime CreatedAt { get; set; }
}
