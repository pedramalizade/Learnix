using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions
{
    internal class BaseIdNullException : CourseManagementException
    {
        public BaseIdNullException() : base("Id Can Not Be Empty")
        {
        }
    }
}
