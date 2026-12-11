using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidFullNameLengthException : CourseManagementException
    {
        public InvalidFullNameLengthException() : base("FullName Can Not Be More Than 50 Charactor.")
        {
            
        }
    }
}
