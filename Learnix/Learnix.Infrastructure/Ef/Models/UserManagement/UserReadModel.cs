using Learnix.Infrastructure.Ef.Models.CourseManagement;

namespace Learnix.Infrastructure.Ef.Models.UserManagement
{
    public class UserReadModel : BaseReadModel
    {
        public string FullName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsConfirmed { get; set; }
        public IReadOnlyList<CourseAttendeeReadModel> CourseAttendees{ get; set; }
        public IReadOnlyList<UserRoleReadModel> UserRoles { get; set; }
    }
}
