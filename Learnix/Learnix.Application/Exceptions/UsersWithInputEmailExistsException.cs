using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Application.Exceptions
{
    public class UsersWithInputEmailExistsException : UserManagementException
    {
        public UsersWithInputEmailExistsException() : base("User With Input Email Is Exists.")
        {
            
        }
    }
}
