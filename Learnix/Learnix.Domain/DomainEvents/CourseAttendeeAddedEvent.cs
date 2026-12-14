using Learnix.Domain.Entities.CourseManagenemt;
using LearnixWithDDD.Shared.Abstraction.Domain;

namespace Learnix.Domain.DomainEvents
{
    public record CourseAttendeeAddedEvent(Course course,CourseAttendee courseAttendee) : IDomainEvent
    {

    }
}
