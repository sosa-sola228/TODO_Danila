namespace TodoApp.Web.Contracts;

public record RegisterRequest(string? Login, string? Password);

public record LoginRequest(string? Login, string? Password);

public record AuthResponse(string Token, UserResponse User);

public record UserResponse(int Id, string Login, bool IsAdmin);

public record TaskRequest(string? Header, string? BodyText, bool IsDone);

public record TaskResponse(int Id, string Header, string BodyText, bool IsDone, DateTime CreatedAt);

public record ErrorResponse(string Error);

public record HealthResponse(string Status, DateTimeOffset Time);
