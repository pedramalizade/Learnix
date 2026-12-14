using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public interface ILessonFactory
    {
        Lesson Create(BaseId id, Title title, VideoUrl videoUrl, BaseId courseCatalogId);
    }
}
