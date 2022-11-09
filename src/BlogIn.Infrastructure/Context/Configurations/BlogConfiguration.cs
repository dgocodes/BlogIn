using BlogIn.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogIn.Infrastructure.Context.Configurations;
internal class BlogConfiguration : IEntityTypeConfiguration<Blog>
{
    public void Configure(EntityTypeBuilder<Blog> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasColumnType("varchar")
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(x => x.Active)
               .HasDefaultValue(true)
               .IsRequired();
    }
}
