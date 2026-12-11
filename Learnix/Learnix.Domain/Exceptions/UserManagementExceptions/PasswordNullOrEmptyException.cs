using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class PasswordNullOrEmptyException : UserManagementException
    {
        public PasswordNullOrEmptyException() : base("Password Can Not Be Empty.")
        {
            
        }
    }
}
