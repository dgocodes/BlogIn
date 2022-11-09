using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Core.Enum;
using BlogIn.Domain.Repositories;
using BlogIn.Infrastructure.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace BlogIn.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BloginContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserRepository(BloginContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private Guid GetUserId()
        => Guid.Parse(_httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");

    public async Task<bool> AnyAsync(Expression<Func<User, bool>> predicate) =>
        await _context.Users.AnyAsync(predicate);

    public async Task CreateAsync(User User)
    {
        await _context.Users.AddAsync(User);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User User)
    {
        _context.Users.Remove(User);
        await _context.SaveChangesAsync();
    }

    public async Task<User?> FirstOrDefaultAsync(Expression<Func<User, bool>> predicate) =>
        await _context.Users.FirstOrDefaultAsync(predicate);

    public async Task<IEnumerable<User>> GetAllAsync(Expression<Func<User, bool>>? predicate = null)
    {
        if (predicate is not null)
            return await _context.Users.Where(predicate).ToListAsync();

        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id) =>
        await _context.Users.FindAsync(id);

    public async Task<bool> IsAdmin() =>
        await _context.Users.AnyAsync(u => u.Role.Equals(UserRole.Admin));

    public async Task UpdateAsync(User User)
    {
        _context.Users.Entry(User).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}
