using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.CourseManagementExceptions
{
    internal class InvalidBioGraphyLengthException : CourseManagementException
    {
        public InvalidBioGraphyLengthException() : base("BioGraphy Can Not Be More Than 300 Charactor")
        {
        }
    }
}
