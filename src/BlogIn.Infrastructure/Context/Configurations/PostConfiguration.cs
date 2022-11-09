using BlogIn.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogIn.Infrastructure.Context.Configurations;
internal class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
               .HasColumnType("varchar")
               .HasMaxLength(500)
               .IsRequired();

        builder.HasOne(x => x.Blog)
               .WithMany()
               .HasForeignKey(x => x.BlogId)
               .IsRequired();

        builder.HasOne(x => x.User)
               .WithMany()
               .HasForeignKey(x => x.UserId)
               .IsRequired();

        builder.Property(x => x.Active)
               .HasDefaultValue(true)
               .IsRequired();
    }
}
