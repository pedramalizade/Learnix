using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class DescriptionNullOrEmptyException : CourseManagementException
    {
        public DescriptionNullOrEmptyException() : base("Descripthion Can Not Be Empty.")
        {
            
        }
    }
}
