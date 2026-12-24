namespace Learnix.Application.Services
{
    public interface IUserReadModelService
    {
        Task<bool> IdUserExistByEmail(string email);
    }
}
