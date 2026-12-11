using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class InvalidEmailException : UserManagementException
    {
        public InvalidEmailException() : base("Email Is Invalid")
        {
            
        }
    }
}
