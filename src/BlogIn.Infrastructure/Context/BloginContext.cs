using BlogIn.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogIn.Infrastructure.Context;
public class BloginContext : DbContext
{
    public BloginContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<Blog> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
}
