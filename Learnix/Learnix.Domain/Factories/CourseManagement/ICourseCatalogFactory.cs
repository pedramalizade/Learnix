using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public interface ICourseCatalogFactory
    {
        CourseCatalog Create(BaseId id, Title title, Description description, BaseId courseId);
    }
}
