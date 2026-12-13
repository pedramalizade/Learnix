using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    public class CourseCatalogsNotFoundException : CourseManagementException
    {
        public CourseCatalogsNotFoundException() : base("Course Catalog Not Found.")
        {
            
        }
    }
}
