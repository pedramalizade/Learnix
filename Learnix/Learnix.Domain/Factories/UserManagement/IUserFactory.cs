using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.UserManagement
{
    public interface IUserFactory
    {
        User Create(BaseId id, UserName userName, Password password, Email email, bool isConfirmed);
    }
}
