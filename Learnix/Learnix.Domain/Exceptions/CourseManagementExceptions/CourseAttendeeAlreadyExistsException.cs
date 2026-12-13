using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class CourseAttendeeAlreadyExistsException : CourseManagementException
    {
        public CourseAttendeeAlreadyExistsException() : base("Course Attendee Aleady Exists.")
        {
            
        }
    }
}
