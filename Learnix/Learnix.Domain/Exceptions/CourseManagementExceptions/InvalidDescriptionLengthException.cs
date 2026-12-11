using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidDescriptionLengthException : CourseManagementException
    {
        public InvalidDescriptionLengthException() : base("Description Can Not Be More Than 50 Charactor")
        {
            
        }
    }
}
