using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TodoApp.Application.Exceptions;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;
using TodoApp.Web.Contracts;

namespace TodoApp.Web;

public sealed class ApiServer
{
    private const string TasksPath = "/api/tasks/";
    private const string BearerPrefix = "Bearer ";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly AuthService _authService;
    private readonly TaskService _taskService;
    private readonly TokenStore _tokens = new();
    private readonly HttpListener _listener = new();

    public ApiServer(AuthService authService, TaskService taskService)
    {
        _authService = authService;
        _taskService = taskService;
    }

    public async Task RunAsync(string prefix)
    {
        _listener.Prefixes.Add(prefix);
        _listener.Start();

        Console.WriteLine($"API запущен: {prefix}");
        Console.WriteLine("GET    /health             — проверка доступности сервера");
        Console.WriteLine("POST   /api/auth/register  — регистрация");
        Console.WriteLine("POST   /api/auth/login     — вход, возвращает токен");
        Console.WriteLine("GET    /api/tasks          — задачи текущего пользователя");
        Console.WriteLine("GET    /api/tasks/{id}     — одна задача");
        Console.WriteLine("POST   /api/tasks          — создать задачу");
        Console.WriteLine("PUT    /api/tasks/{id}     — изменить задачу");
        Console.WriteLine("DELETE /api/tasks/{id}     — удалить задачу");
        Console.WriteLine("Защищённые маршруты ждут заголовок: Authorization: Bearer <token>");
        Console.WriteLine("Остановить: Ctrl+C");
        Console.WriteLine();

        while (true)
        {
            HttpListenerContext context = await _listener.GetContextAsync();
            _ = Task.Run(() => Handle(context));
        }
    }

    private void Handle(HttpListenerContext context)
    {
        try
        {
            HttpListenerRequest request = context.Request;
            string method = request.HttpMethod.ToUpperInvariant();
            string path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/');

            if (path.Length == 0)
            {
                path = "/";
            }

            if (method == "OPTIONS")
            {
                WriteEmpty(context, 204);
                return;
            }
            if (path == "/health")
            {
                if (method == "GET")
                {
                    WriteJson(context, 200, new HealthResponse("ok", DateTimeOffset.Now));
                    return;
                }

                WriteJson(context, 405, new ErrorResponse("Метод не поддерживается для этого маршрута."));
                return;
            }

            if (method == "POST" && path == "/api/auth/register")
            {
                Register(context);
                return;
            }

            if (method == "POST" && path == "/api/auth/login")
            {
                Login(context);
                return;
            }

            if (path == "/api/tasks" || path.StartsWith(TasksPath, StringComparison.Ordinal))
            {
                int? userId = Authenticate(context);

                if (userId is null)
                {
                    return;
                }

                HandleTasks(context, method, path, userId.Value);
                return;
            }

            WriteJson(context, 404, new ErrorResponse("Маршрут не найден."));
        }
        catch (ValidationException ex)
        {
            WriteJson(context, 400, new ErrorResponse(ex.Message));
        }
        catch (AuthException ex)
        {
            WriteJson(context, 401, new ErrorResponse(ex.Message));
        }
        catch (NotFoundException ex)
        {
            WriteJson(context, 404, new ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            WriteJson(context, 500, new ErrorResponse(ex.Message));
        }
    }

    private void HandleTasks(HttpListenerContext context, string method, string path, int userId)
    {
        if (path == "/api/tasks")
        {
            if (method == "GET")
            {
                List<TaskResponse> tasks = _taskService.GetTasks(userId).Select(ToResponse).ToList();
                WriteJson(context, 200, tasks);
                return;
            }

            if (method == "POST")
            {
                CreateTask(context, userId);
                return;
            }
        }

        if (path.StartsWith(TasksPath, StringComparison.Ordinal)
            && int.TryParse(path[TasksPath.Length..], out int taskId))
        {
            switch (method)
            {
                case "GET":
                    WriteJson(context, 200, ToResponse(_taskService.Get(taskId, userId)));
                    return;
                case "PUT":
                    UpdateTask(context, userId, taskId);
                    return;
                case "DELETE":
                    _taskService.Delete(taskId, userId);
                    WriteEmpty(context, 204);
                    return;
            }
        }

        WriteJson(context, 405, new ErrorResponse("Метод не поддерживается для этого маршрута."));
    }

    private void Register(HttpListenerContext context)
    {
        RegisterRequest? model = ReadBody<RegisterRequest>(context);

        if (model is null)
        {
            return;
        }

        User user = _authService.Register(model.Login, model.Password);
        string token = _tokens.Issue(user.Id);

        WriteJson(context, 201, new AuthResponse(token, ToUser(user)));
    }

    private void Login(HttpListenerContext context)
    {
        LoginRequest? model = ReadBody<LoginRequest>(context);

        if (model is null)
        {
            return;
        }

        User user = _authService.Login(model.Login, model.Password);
        string token = _tokens.Issue(user.Id);

        WriteJson(context, 200, new AuthResponse(token, ToUser(user)));
    }

    private void CreateTask(HttpListenerContext context, int userId)
    {
        TaskRequest? model = ReadBody<TaskRequest>(context);

        if (model is null)
        {
            return;
        }

        TodoTask task = _taskService.Create(userId, model.Header, model.BodyText);
        WriteJson(context, 201, ToResponse(task));
    }

    private void UpdateTask(HttpListenerContext context, int userId, int taskId)
    {
        TaskRequest? model = ReadBody<TaskRequest>(context);

        if (model is null)
        {
            return;
        }

        _taskService.Update(taskId, userId, model.Header, model.BodyText, model.IsDone);
        WriteJson(context, 200, ToResponse(_taskService.Get(taskId, userId)));
    }

    private int? Authenticate(HttpListenerContext context)
    {
        string header = context.Request.Headers["Authorization"] ?? string.Empty;

        if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
            || !_tokens.TryGetUserId(header[BearerPrefix.Length..].Trim(), out int userId))
        {
            WriteJson(
                context,
                401,
                new ErrorResponse("Нужен токен: Authorization: Bearer <token>. Получите его в /api/auth/login."));
            return null;
        }

        return userId;
    }

    private static T? ReadBody<T>(HttpListenerContext context) where T : class
    {
        using var reader = new StreamReader(
            context.Request.InputStream,
            context.Request.ContentEncoding ?? Encoding.UTF8);

        string body = reader.ReadToEnd();

        if (string.IsNullOrWhiteSpace(body))
        {
            WriteJson(context, 400, new ErrorResponse("Тело запроса пустое."));
            return null;
        }

        try
        {
            T? model = JsonSerializer.Deserialize<T>(body, JsonOptions);

            if (model is null)
            {
                WriteJson(context, 400, new ErrorResponse("Некорректный JSON."));
            }

            return model;
        }
        catch (JsonException)
        {
            WriteJson(context, 400, new ErrorResponse("Некорректный JSON."));
            return null;
        }
    }

    private static TaskResponse ToResponse(TodoTask task)
    {
        return new TaskResponse(task.Id, task.Header, task.BodyText, task.IsDone, task.CreatedAt);
    }

    private static UserResponse ToUser(User user)
    {
        return new UserResponse(user.Id, user.Login, user.IsAdmin);
    }

    private static void WriteJson(HttpListenerContext context, int statusCode, object body)
    {
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(body, body.GetType(), JsonOptions);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength64 = data.Length;
        AddCorsHeaders(context);

        context.Response.OutputStream.Write(data, 0, data.Length);
        context.Response.Close();
    }

    private static void WriteEmpty(HttpListenerContext context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentLength64 = 0;
        AddCorsHeaders(context);
        context.Response.Close();
    }

    private static void AddCorsHeaders(HttpListenerContext context)
    {
        context.Response.Headers["Access-Control-Allow-Origin"] = "*";
        context.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization";
        context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
    }
}
