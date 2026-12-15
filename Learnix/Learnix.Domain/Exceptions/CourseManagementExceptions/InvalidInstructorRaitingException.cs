using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class InvalidInstructorRaitingException : CourseManagementException
    {
        public InvalidInstructorRaitingException() : base("Instructor Raiting Could Not Be Negative.")
        {
            
        }
    }
}
