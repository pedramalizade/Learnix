using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.UserManagementExceptions
{
    internal class RoleNameNullOrEmptyException : UserManagementException
    {
        public RoleNameNullOrEmptyException() : base("RoleName Can Not Be Empty.")
        {
            
        }
    }
}
