using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class InvalidPasswordException : UserManagementException
    {
        public InvalidPasswordException() : base("Password Is Invalid.")
        {
            
        }
    }
}
