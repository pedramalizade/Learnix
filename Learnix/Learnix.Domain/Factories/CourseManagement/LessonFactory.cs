using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public class LessonFactory : ILessonFactory
    {
        public Lesson Create(BaseId id, Title title, VideoUrl videoUrl, BaseId courseCatalogId)
        {
            return new Lesson(id, title, videoUrl, courseCatalogId);
        }
    }
}
