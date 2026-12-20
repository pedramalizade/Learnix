using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Learnix.Infrastructure.Ef.Configs.WriteConfigs
{
    internal sealed partial class WriteConfiguration : IEntityTypeConfiguration<User>, IEntityTypeConfiguration<Role>,
        IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            var userNameConverter = new ValueConverter<UserName, string>(un => un.Value, un => new UserName(un));
            var passwordConverter = new ValueConverter<Password, string>(p => p.Value, p => new Password(p));
            var emailConverter = new ValueConverter<Email, string>(e => e.Value, e => new Email(e));

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).HasConversion(idConverter);
            builder.Property(typeof(UserName), "_userName").HasConversion(userNameConverter).HasColumnName("UserName");
            builder.Property(typeof(Password), "_password").HasConversion(passwordConverter).HasColumnName("Password");
            builder.Property(typeof(Email), "_email").HasConversion(emailConverter).HasColumnName("Email");
            builder.Property(typeof(bool), "_isConfirmed").HasColumnName("IsConfirmed");

            builder.HasMany(typeof(CourseAttendee), "_courseAttendees").WithOne().HasForeignKey("_userId");
            builder.HasMany(typeof(UserRole), "_userRoles").WithOne().HasForeignKey("_userId");

            builder.ToTable("Users");
        }

        public void Configure(EntityTypeBuilder<Role> builder)
        {
            var roleNameConverter = new ValueConverter<RoleName, string>(rn => rn.Value, rn => new RoleName(rn));

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).HasConversion(idConverter);
            builder.Property(typeof(RoleName), "_roleName").HasConversion(roleNameConverter).HasColumnName("RoleName");
            
            builder.HasMany(typeof(UserRole), "_userRole").WithOne().HasForeignKey("_roleId");

            builder.ToTable("Roles");

        }

        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.HasKey("_userId", "roleId");

            builder.Property(typeof(BaseId), "_userId").HasConversion(idConverter).HasColumnName("UserId");
            builder.Property(typeof(BaseId), "_roleId").HasConversion(idConverter).HasColumnName("RoleId");

            builder.HasOne<User>().WithMany("_userRoles").HasForeignKey("_userId");
            builder.HasOne<Role>().WithMany("_userRoles").HasForeignKey("_roleId");

            builder.ToTable("UserRoles");
        }
    }
}
