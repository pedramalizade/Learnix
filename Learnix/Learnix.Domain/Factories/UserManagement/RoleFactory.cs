using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.UserManagement
{
    public class RoleFactory : IRoleFactory
    {
        public Role Create(BaseId id, RoleName roleName)
        {
            return new Role(id, roleName);
        }
    }
}
