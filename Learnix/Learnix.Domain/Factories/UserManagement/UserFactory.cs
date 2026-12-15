using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.UserManagement
{
    public class UserFactory : IUserFactory
    {
        public User Create(BaseId id, UserName userName, Password password, Email email, bool isConfirmed)
        {
            return new User(id, userName, password, email, isConfirmed);
        }
    }
}
