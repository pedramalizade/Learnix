using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Exceptions.CourseManagementExceptions;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.CourseManagement
{
    public class InstructorFactory : IInstructorFactory
    {
        public Instructor CreateWithoutExperienceAndRaiting(BaseId id, FullName fullName, BioGraphy bio)
        {
            return new Instructor(id, fullName, bio);
        }

        public Instructor CreateWithExperienceAndWithoutRaiting(BaseId id, FullName fullName, BioGraphy bio, int experience)
        {
            if(experience < 3)
            {
                throw new InvalidInstructorExperienceException();
            }

            return new Instructor(id, fullName, bio, experience);
        }

        public Instructor CreateWithExperienceAndRaiting(BaseId id, FullName fullName, BioGraphy bio, int experience, double raiting)
        {
            if (experience < 3)
            {
                throw new InvalidInstructorExperienceException();
            }
            if(raiting < 0)
            {
                throw new InvalidInstructorRaitingException();
            }

            return new Instructor(id, fullName, bio, experience, raiting);
        }
    }
}
