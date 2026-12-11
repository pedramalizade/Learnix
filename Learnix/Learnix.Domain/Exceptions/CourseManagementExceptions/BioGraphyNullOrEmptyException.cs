using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class BioGraphyNullOrEmptyException : CourseManagementException
    {
        public BioGraphyNullOrEmptyException() : base("Biography Can Not Be Empty")
        {
        }
    }
}
