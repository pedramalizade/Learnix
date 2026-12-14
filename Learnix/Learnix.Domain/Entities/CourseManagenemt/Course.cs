using Learnix.Domain.DomainEvents;
using Learnix.Domain.Exceptions.CourseManagementExceptions;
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
            RaiseDomainEvent(new NewCourseCreatedEvent(this));
        }

        public Course()
        {

        }

        // Course Attendee
        public void AddCourseAttendee(CourseAttendee courseAttendee)
        {
            var attendeeExists = _courseAttendees.Any(x => x.Id == courseAttendee.Id);
            if (attendeeExists)
            {
                throw new CourseAttendeeAlreadyExistsException();
            }
            _courseAttendees.AddLast(courseAttendee);
            RaiseDomainEvent(new CourseAttendeeAddedEvent(this, courseAttendee));
        }

        public void RemoveCourseAttendee(BaseId id)
        {
            var attendee = GetAttendee(id);
            _courseAttendees.Remove(attendee);
        }

        private CourseAttendee GetAttendee(BaseId id)
        {
            var attendee = _courseAttendees.SingleOrDefault(x => x.Id == id);
            if (attendee == null)
            {
                throw new CourseAttendeeNotFoundException();
            }
            return attendee;
        }

        // Course Catalog
        public void AddCourseCatalog(CourseCatalog courseCatalog)
        {
            var catalogExists = _courseCatalogs.Any(x => x.Id == courseCatalog.Id);
            if (catalogExists)
            {
                throw new CourseCatalogsAlreadyExistsException();
            }
            _courseCatalogs.AddLast(courseCatalog);
        }

        public void RemoveCourseCatalog(BaseId id)
        {
            var catalog = GetCatalog(id);
            _courseCatalogs.Remove(catalog);
        }

        private CourseCatalog GetCatalog(BaseId id)
        {
            var catalog = _courseCatalogs.SingleOrDefault(x => x.Id == id);
            if (catalog == null)
            {
                throw new CourseCatalogsNotFoundException();
            }
            return catalog;
        }
    }
}
