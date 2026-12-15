using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public interface IInstructorFactory
    {
        Instructor CreateWithoutExperienceAndRaiting(BaseId id, FullName fullName, BioGraphy bio);
        Instructor CreateWithExperienceAndWithoutRaiting(BaseId id, FullName fullName, BioGraphy bio, int experience);
        Instructor CreateWithExperienceAndRaiting(BaseId id, FullName fullName, BioGraphy bio, int experience, double raiting);
    }
}
