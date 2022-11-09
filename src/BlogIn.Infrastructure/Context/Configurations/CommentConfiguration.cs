using BlogIn.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogIn.Infrastructure.Context.Configurations;
internal class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
               .HasColumnType("varchar")
               .HasMaxLength(300)
               .IsRequired();

        builder.HasOne(x => x.Post)
               .WithMany()
               .HasForeignKey(x => x.PostId)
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
