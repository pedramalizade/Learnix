using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Application.Exceptions
{
    public class CourseWithInputNameExistsException : CourseManagementException
    {
        public CourseWithInputNameExistsException() : base("Course With Input Name Exists")
        {
            
        }
    }
}
