using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class CourseCatalogsAlreadyExistsException : CourseManagementException
    {
        public CourseCatalogsAlreadyExistsException() : base("Course Catalog Already Exists.")
        {
            
        }
    }
}
