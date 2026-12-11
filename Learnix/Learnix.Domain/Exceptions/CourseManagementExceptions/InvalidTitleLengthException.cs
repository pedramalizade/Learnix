using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidTitleLengthException : CourseManagementException
    {
        public InvalidTitleLengthException() : base("Title Can Not Be More Than 50 Charactor.")
        {
            
        }
    }
}
