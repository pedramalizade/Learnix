using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class UserNameNullOrEmptyException : UserManagementException
    {
        public UserNameNullOrEmptyException() : base("UserName Can Not Be Empty.")
        {
            
        }
    }
}
