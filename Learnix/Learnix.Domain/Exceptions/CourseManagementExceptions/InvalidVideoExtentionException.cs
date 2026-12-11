using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidVideoExtentionException : CourseManagementException
    {
        public InvalidVideoExtentionException() : base("VideoUrl Only Can Ended with '.mp4'.")
        {

        }
    }
}
