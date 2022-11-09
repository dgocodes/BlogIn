using BlogIn.Domain.Core.Entities;
using System.Linq.Expressions;

namespace BlogIn.Domain.Repositories;

public interface IBlogRepository
{
    Task<IEnumerable<Blog>> GetAllAsync(Expression<Func<Blog, bool>>? predicate = null);
    Task<Blog?> GetByIdAsync(Guid id);
    Task CreateAsync(Blog blog);
    Task UpdateAsync(Blog blog);
    Task DeleteAsync(Blog blog);
    Task<bool> AnyAsync(Expression<Func<Blog, bool>> predicate);
    Task<Blog?> FirstOrDefaultAsync(Expression<Func<Blog, bool>> predicate);
}
