using Microsoft.EntityFrameworkCore;
using UserCrudApp.Entities;

namespace UserCrudApp.Services;

public class UserService
{
    public async Task<int> CreateUserAsync(string name, int age)
    {
        await using var context = new AppDbContext();

        var user = new User { Name = name, Age = age };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        return user.Id;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await using var context = new AppDbContext();
        return await context.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        await using var context = new AppDbContext();
        return await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task UpdateUserAsync(int id, string newName, int newAge)
    {
        await using var context = new AppDbContext();

        var user = await context.Users.FindAsync(id);
        if (user == null) return;

        user.Name = newName;
        user.Age = newAge;

        await context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        await using var context = new AppDbContext();

        var user = await context.Users.FindAsync(id);
        if (user == null) return;

        context.Users.Remove(user);
        await context.SaveChangesAsync();
    }
}