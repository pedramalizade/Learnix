using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course
{
    public record AddCourse(BaseId id, Title title, Description description, bool isFree, Price price, BaseId instructorId) : ICommand
    {
    }
}
