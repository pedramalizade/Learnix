using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Application.Exceptions
{
    public class CourseNotFoundException : CourseManagementException
    {
        public CourseNotFoundException() : base("Course Not Found.")
        {
            
        }
    }
}
