using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class VideoUrlNullOrEmptyException : CourseManagementException
    {
        public VideoUrlNullOrEmptyException() : base("VideoUrl Can Not Be Empty.")
        {
            
        }
    }
}
