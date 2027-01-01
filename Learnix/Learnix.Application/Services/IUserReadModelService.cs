using Learnix.Application.Models.UserManagement;

namespace Learnix.Application.Services
{
    public interface IUserReadModelService
    {
        Task<bool> IsUserExistByEmail(string email);
        Task<UserReadModel> GetUserById(Guid id);
        Task<IEnumerable<UserReadModel>> GetUsers();
    }
}
