namespace TodoApp.Domain.Entities;

public class TodoTask
{
    public int Id { get; set; }

    public int OwnerId { get; set; }

    public string Header { get; set; } = string.Empty;

    public string BodyText { get; set; } = string.Empty;

    public bool IsDone { get; set; }

    public DateTime CreatedAt { get; set; }
}
