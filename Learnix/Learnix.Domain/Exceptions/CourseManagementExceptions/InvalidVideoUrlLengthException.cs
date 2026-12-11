using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidVideoUrlLengthException : CourseManagementException
    {
        public InvalidVideoUrlLengthException() : base("VideoUrl Can Not Be More Than 50 Charactor.")
        {
            
        }
    }
}
