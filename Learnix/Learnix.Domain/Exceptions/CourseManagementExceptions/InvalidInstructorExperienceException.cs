using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class InvalidInstructorExperienceException : CourseManagementException
    {
        public InvalidInstructorExperienceException() : base("Experience Could Not Be Less Than 3 Years.")
        {
            
        }
    }
}
