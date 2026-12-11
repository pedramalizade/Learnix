using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class EmailNullOrEmptyException : UserManagementException
    {
        public EmailNullOrEmptyException() : base("Email Can Not Be Empty.")
        {
            
        }
    }
}
