using Learnix.Infrastructure.Ef.Configs.ReadConfigs;
using Learnix.Infrastructure.Ef.Models.CourseManagement;
using Learnix.Infrastructure.Ef.Models.PaymentManagement;
using Learnix.Infrastructure.Ef.Models.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Context
{
    internal sealed class ReadDbContext : DbContext
    {
        #region Course Management DbSet
        public DbSet<CourseReadModel> Courses { get; set; }
        public DbSet<CourseCatalogReadModel> CourseCatalogs { get; set; }
        public DbSet<CourseAttendeeReadModel> CourseAttendees { get; set; }
        public DbSet<LessonReadModel> Lessons { get; set; }
        public DbSet<InstructorReadModel> Instructors { get; set; }
        #endregion

        #region User Management DbSet
        public DbSet<UserReadModel> Users { get; set; }
        public DbSet<RoleReadModel> Roles { get; set; }
        public DbSet<UserRoleReadModel> UserRoles { get; set; }
        #endregion

        #region Payment Management DbSet
        public DbSet<InvoiceReadModel> Invoices { get; set; }
        #endregion

        public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var configuration = new ReadConfiguration();

            #region Course Management Configurations
            modelBuilder.ApplyConfiguration<CourseReadModel>(configuration);
            modelBuilder.ApplyConfiguration<CourseCatalogReadModel>(configuration);
            modelBuilder.ApplyConfiguration<CourseAttendeeReadModel>(configuration);
            modelBuilder.ApplyConfiguration<LessonReadModel>(configuration);
            modelBuilder.ApplyConfiguration<InstructorReadModel>(configuration);
            #endregion

            #region User Management Configurations
            modelBuilder.ApplyConfiguration<UserReadModel>(configuration);
            modelBuilder.ApplyConfiguration<RoleReadModel>(configuration);
            modelBuilder.ApplyConfiguration<UserRoleReadModel>(configuration);
            #endregion

            #region Payment Management Configurations
            modelBuilder.ApplyConfiguration<InvoiceReadModel>(configuration);
            #endregion
        }
    }
}
