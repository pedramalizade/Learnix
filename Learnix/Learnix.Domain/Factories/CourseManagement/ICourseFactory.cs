using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public interface ICourseFactory
    {
        Course Create(BaseId id, Title title, Description description, bool isFree, Price price, BaseId instructorId);
    }
}
