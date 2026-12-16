using Learnix.Infrastructure.Ef.Models.UserManagement;

namespace Learnix.Infrastructure.Ef.Models.CourseManagement
{
    public class CourseAttendeeReadModel : BaseReadModel
    {
        public Guid UserId { get; set; }
        public UserReadModel User{ get; set; }
        public Guid CourseId { get; set; }
        public CourseReadModel Course { get; set; }
    }
}
