using Learnix.Application.Models.CourseManagement;

namespace Learnix.Application.Services
{
    public interface ICourseReadModelService
    {
        Task<bool> IsCourseExistsByName(string courseName);

        Task<CourseReadModel> GetCourseById(Guid id);
        Task<IEnumerable<CourseReadModel>> SearchCourses(string searchPhrase);
    }
}
