using BlogIn.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogIn.Infrastructure.Context.Configurations;
internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasColumnType("varchar")
               .HasMaxLength(45)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasColumnType("varchar")
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(x => x.PasswordHash) 
               .IsRequired();

        builder.Property(x => x.PasswordSalt)
               .IsRequired();

        builder.Property(x => x.Active)
               .HasDefaultValue(true)
               .IsRequired();
    }
}
