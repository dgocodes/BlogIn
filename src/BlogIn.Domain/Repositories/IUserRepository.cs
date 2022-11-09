using BlogIn.Domain.Core.Entities;
using System.Linq.Expressions;

namespace BlogIn.Domain.Repositories;

public interface IUserRepository
{
    Task<bool> IsAdmin();
    Task<bool> AnyAsync(Expression<Func<User, bool>> predicate);
    Task<User?> FirstOrDefaultAsync(Expression<Func<User, bool>> predicate);
    Task<IEnumerable<User>> GetAllAsync(Expression<Func<User, bool>>? predicate = null);
    Task<User?> GetByIdAsync(Guid id);
    Task CreateAsync(User User);
    Task UpdateAsync(User User);
    Task DeleteAsync(User User);
}
