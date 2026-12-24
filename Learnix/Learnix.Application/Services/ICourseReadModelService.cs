namespace Learnix.Application.Services
{
    public interface ICourseReadModelService
    {
        Task<bool> IsExistByName(string courseName);
    }
}
