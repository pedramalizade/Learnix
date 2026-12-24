using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.Repositories.UserManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Infrastructure.Ef.Repositories
{
    public class UserRepository : IUserRepository
    {
        public Task AddAsync(User entity)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<User>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<User> GetAsync(BaseId id)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(User entity)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(User entity)
        {
            throw new NotImplementedException();
        }
    }
}
