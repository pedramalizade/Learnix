using Learnix.Domain.Primitives;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Entities.CourseManagenemt
{
    public class Course : BaseEntity
    {
        private Title _title;
        private Description _description;
        private bool _isFree;
        private Price _price;
        private BaseId _instructorId;

        private LinkedList<CourseAttendee> _courseAttendees;
        private LinkedList<CourseCatalog> _courseCatalogs;

        internal Course(BaseId id, Title title, Description description, bool isFree, Price price, BaseId instructorId) : base(id)
        {
            _title = title;
            _description = description;
            _isFree = isFree;
            _price = price;
            _instructorId = instructorId;
        }

        public Course(BaseId id) : base(id)
        {

        }
    }
}
