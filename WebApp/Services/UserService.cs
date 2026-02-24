namespace WebApp.Services

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

public class UserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UserExists(string username)
    {
        return await _context.Users.AnyAsync(u => u.UserName == username);
    }

    public async Task SaveUser(AppUser user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new Exception("An error occurred while saving the user.");
        }
    }

    public async Task AssignRole(AppUser user, string role)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));
        user.Role = role;
        await _context.SaveChangesAsync();
    }
}