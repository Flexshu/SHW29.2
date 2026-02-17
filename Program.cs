using System.Diagnostics;
using UserCrudApp.Services;

namespace UserCrudApp;

class Program
{
    static async Task Main()
    {
        var service = new UserService();

        Console.WriteLine("Creating users...");

        var tasks = new List<Task<int>>();

        for (int i = 0; i < 10; i++)
        {
            int index = i;
            tasks.Add(Task.Run(() => service.CreateUserAsync($"User{index}", 20 + index)));
        }

        var stopwatch = Stopwatch.StartNew();

        var ids = await Task.WhenAll(tasks);

        stopwatch.Stop();
        Console.WriteLine($"Parallel insert time: {stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine("Reading all users...");

        var users = await service.GetAllUsersAsync();
        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id} {user.Name} {user.Age}");
        }

        Console.WriteLine("Updating users in parallel...");

        stopwatch.Restart();

        var updateTasks = ids.Select(id =>
            Task.Run(() => service.UpdateUserAsync(id, $"Updated{id}", 99)));

        await Task.WhenAll(updateTasks);

        stopwatch.Stop();
        Console.WriteLine($"Parallel update time: {stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine("Deleting users in parallel...");

        stopwatch.Restart();

        var deleteTasks = ids.Select(id =>
            Task.Run(() => service.DeleteUserAsync(id)));

        await Task.WhenAll(deleteTasks);

        stopwatch.Stop();
        Console.WriteLine($"Parallel delete time: {stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine("Done.");
    }
}