using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public class CourseAttendeeFactory : ICourseAttendeeFactory
    {
        public CourseAttendee Create(BaseId id, BaseId courseId, BaseId userId)
        {
           return new CourseAttendee(id, courseId, userId);
        }
    }
}
