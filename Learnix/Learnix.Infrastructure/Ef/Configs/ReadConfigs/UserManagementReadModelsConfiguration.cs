using Learnix.Infrastructure.Ef.Models.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Learnix.Infrastructure.Ef.Configs.ReadConfigs
{
    internal sealed partial class ReadConfiguration : IEntityTypeConfiguration<UserReadModel>, IEntityTypeConfiguration<RoleReadModel>,
        IEntityTypeConfiguration<UserRoleReadModel>
    {
        public void Configure(EntityTypeBuilder<UserReadModel> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            
            builder.Property(u => u.UserName);
            builder.Property(u => u.Password);
            builder.Property(u => u.Email);
            builder.Property(u => u.IsConfirmed);
            builder.HasMany(u => u.CourseAttendees).WithOne(ca => ca.User).HasForeignKey(ca => ca.UserId);
            builder.HasMany(u => u.Invoices).WithOne(i => i.User).HasForeignKey(i => i.UserId);
            builder.HasMany(u => u.UserRoles).WithOne(ur => ur.User).HasForeignKey(ur => ur.UserId);
        }

        public void Configure(EntityTypeBuilder<RoleReadModel> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RoleName);
            builder.Property(r => r.UserRoles);
            builder.HasMany(r => r.UserRoles).WithOne(ur => ur.Role).HasForeignKey(ur => ur.RoleId);
        }

        public void Configure(EntityTypeBuilder<UserRoleReadModel> builder)
        {
            builder.ToTable("UserRoles");
            builder.HasKey(ur => new { ur.UserId , ur.RoleId });

            builder.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
            builder.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);
        }
    }
}
