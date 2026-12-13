using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class CourseAttendeeNotFoundException : CourseManagementException
    {
        public CourseAttendeeNotFoundException() : base("Course Attendee Not Found")
        {
            
        }
    }
}
