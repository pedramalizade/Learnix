using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class FullNameNullOrEmptyException : CourseManagementException
    {
        public FullNameNullOrEmptyException() : base("FullName Can Not Be Empty.")
        {
            
        }
    }
}
