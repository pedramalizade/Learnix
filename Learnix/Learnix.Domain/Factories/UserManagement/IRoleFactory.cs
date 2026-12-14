using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.UserManagement
{
    public interface IRoleFactory
    {
        Role Create(BaseId id, RoleName roleName);
    }
}
