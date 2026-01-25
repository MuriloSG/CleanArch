
using CleanArch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArch.Infrastructure.EntityConfiguration
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.UserName)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(u => u.Email)
                     .IsRequired()
                     .HasMaxLength(150);
            builder.Property(u => u.Password)
                        .IsRequired()
                        .HasMaxLength(150);
            builder.Property(u => u.IsActive)
                        .IsRequired();
        }
    }
}
