using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using BlogIn.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BlogIn.Infrastructure.Repositories;
internal class BlogRepository : IBlogRepository
{
    private readonly BloginContext _context;

    public BlogRepository(BloginContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Blog blog)
    {
        await _context.Blogs.AddAsync(blog);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Blog blog)
    {
        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();
    }

    public async Task<Blog?> FirstOrDefaultAsync(Expression<Func<Blog, bool>> predicate) => 
        await _context.Blogs.FirstOrDefaultAsync(predicate);
    

    public async Task<IEnumerable<Blog>> GetAllAsync(Expression<Func<Blog, bool>>? predicate = null)
    {
        if (predicate is not null)
            return await _context.Blogs.Where(predicate).ToListAsync();

        return await _context.Blogs.ToListAsync();
    }

    public async Task<bool> AnyAsync(Expression<Func<Blog, bool>> predicate) =>
        await _context.Blogs.AnyAsync(predicate);

    public async Task<Blog?> GetByIdAsync(Guid id) =>
        await _context.Blogs.FindAsync(id);    

    public async Task UpdateAsync(Blog blog)
    {
        _context.Blogs.Entry(blog).State = EntityState.Modified;
        await _context.SaveChangesAsync();  
    }
}
