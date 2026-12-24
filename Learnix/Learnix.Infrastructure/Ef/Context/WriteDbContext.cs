using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Entities.PaymentManagement;
using Learnix.Domain.Entities.UserManagement;
using Learnix.Infrastructure.Ef.Configs.WriteConfigs;
using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Context
{
    internal sealed class WriteDbContext : DbContext
    {
        #region Course Management DbSet
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseCatalog> CourseCatalogs { get; set; }
        public DbSet<CourseAttendee> CourseAttendees { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        #endregion

        #region User Management DbSet
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        #endregion

        #region Payment Management DbSet
        public DbSet<Invoice> Invoices { get; set; }
        #endregion

        public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var configuration = new WriteConfiguration();

            #region Course Management Configurations
            modelBuilder.ApplyConfiguration<Course>(configuration);
            modelBuilder.ApplyConfiguration<CourseCatalog>(configuration);
            modelBuilder.ApplyConfiguration<CourseAttendee>(configuration);
            modelBuilder.ApplyConfiguration<Lesson>(configuration);
            modelBuilder.ApplyConfiguration<Instructor>(configuration);
            #endregion

            #region User Management Configurations
            modelBuilder.ApplyConfiguration<User>(configuration);
            modelBuilder.ApplyConfiguration<Role>(configuration);
            modelBuilder.ApplyConfiguration<UserRole>(configuration);
            #endregion

            #region Payment Management Configurations
            modelBuilder.ApplyConfiguration<Invoice>(configuration);
            #endregion
        }
    }
}
