using Learnix.Domain.Primitives;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Entities.CourseManagenemt
{
    public class Instructor : BaseEntity
    {
        private FullName _fullName;
        private BioGraphy _bio;
        private int _experience;
        private double _raiting;
        private LinkedList<Course> _courses;

        internal Instructor(BaseId id, FullName fullName, BioGraphy bio) : base(id)
        {
            _fullName = fullName;
            _bio = bio;
            _experience = 3;
            _raiting = 0;
        }

        internal Instructor(BaseId id, FullName fullName, BioGraphy bio, int experience) : base(id)
        {
            _fullName = fullName;
            _bio = bio;
            _experience = experience;
            _raiting = 0;
        }

        internal Instructor(BaseId id, FullName fullName, BioGraphy bio, int experience, double raiting) : base(id)
        {
            _fullName = fullName;
            _bio = bio;
            _experience = experience;
            _raiting = raiting;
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
