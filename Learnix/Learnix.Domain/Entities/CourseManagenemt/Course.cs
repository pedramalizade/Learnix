using Learnix.Domain.Primitives;
using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Domain;

namespace Learnix.Domain.Entities.CourseManagenemt
{
    public class Course : AggregateRoot<BaseId>
    {
        private Title _title;
        private Description _description;
        private bool _isFree;
        private Price _price;
        private BaseId _instructorId;

        private LinkedList<CourseAttendee> _courseAttendees;
        private LinkedList<CourseCatalog> _courseCatalogs;

        internal Course(BaseId id, Title title, Description description, bool isFree, Price price, BaseId instructorId)
        {
            Id = id;
            _title = title;
            _description = description;
            _isFree = isFree;
            _price = price;
            _instructorId = instructorId;
        }

        public Course()
        {
            
        }
    }
}
