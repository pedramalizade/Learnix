using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public interface ICourseAttendeeFactory
    {
        CourseAttendee Create(BaseId id, BaseId courseId, BaseId userId);
    }
}
