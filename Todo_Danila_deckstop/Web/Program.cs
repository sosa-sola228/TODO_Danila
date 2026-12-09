using System.Net;
using TodoApp.Application.Security;
using TodoApp.Application.Services;
using TodoApp.Infrastructure.Data;
using TodoApp.Infrastructure.Repositories;
using TodoApp.Web;

string prefix = args.Length > 0 ? args[0] : "http://localhost:8080/";

var connectionFactory = new MySqlConnectionFactory(MySqlConnectionFactory.ResolveConnectionString());
new DbInitializer(connectionFactory).EnsureCreated();

var userRepository = new MySqlUserRepository(connectionFactory);
var taskRepository = new MySqlTaskRepository(connectionFactory);
var passwordHasher = new PasswordHasher();

var authService = new AuthService(userRepository, passwordHasher);
var taskService = new TaskService(taskRepository);

new DemoDataSeeder(userRepository, taskRepository, DbInitializer.DemoLogin).Seed();

var server = new ApiServer(authService, taskService);

try
{
    await server.RunAsync(prefix);
}
catch (HttpListenerException ex)
{
    Console.WriteLine("Не удалось запустить сервер: " + ex.Message);
    Console.WriteLine();
    Console.WriteLine("Обычно помогает одно из двух:");
    Console.WriteLine("  1. запустить Visual Studio или консоль от имени администратора;");
    Console.WriteLine($"  2. разрешить адрес: netsh http add urlacl url={prefix} user=%USERNAME%");
    Console.WriteLine();
    Console.WriteLine("Другой порт можно задать аргументом: dotnet run --project Web -- http://localhost:8081/");
}
