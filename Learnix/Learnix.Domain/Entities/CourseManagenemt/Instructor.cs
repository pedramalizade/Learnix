using Learnix.Domain.Primitives;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Entities.CourseManagenemt
{
    public class Instructor : BaseEntity
    {
        private FullName _fullName;
        private BioGraphy _bio;
        private LinkedList<Course> _courses;

        internal Instructor(BaseId id, FullName fullName, BioGraphy bio) : base(id)
        {
            _fullName = fullName;
            _bio = bio;
        }
        public Instructor(BaseId id) : base(id)
        {

        }

        // Activity مجاز
        public void UpdateFullName(FullName fullName)
        {
            _fullName = fullName;
        }
    }
}
