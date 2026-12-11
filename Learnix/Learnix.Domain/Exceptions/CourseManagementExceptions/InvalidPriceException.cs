using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidPriceException : CourseManagementException
    {
        public InvalidPriceException() : base("Price Can Not Be Negetive")
        {
            
        }
    }
}
