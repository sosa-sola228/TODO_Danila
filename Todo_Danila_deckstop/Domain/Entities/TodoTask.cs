namespace TodoApp.Domain.Entities;

/// <summary>
/// Задача списка дел, принадлежащая одному пользователю.
/// </summary>
public class TodoTask
{
    /// <summary>Уникальный идентификатор задачи в базе данных.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор пользователя-владельца задачи.</summary>
    public int OwnerId { get; set; }

    /// <summary>Короткое название задачи, не длиннее 100 символов.</summary>
    public string Header { get; set; } = string.Empty;

    /// <summary>Необязательное описание задачи, не длиннее 2000 символов.</summary>
    public string BodyText { get; set; } = string.Empty;

    /// <summary>Признак того, что задача выполнена.</summary>
    public bool IsDone { get; set; }

    /// <summary>Дата и время создания задачи.</summary>
    public DateTime CreatedAt { get; set; }
}
