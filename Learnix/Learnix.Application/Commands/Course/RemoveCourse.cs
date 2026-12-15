using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course
{
    public record RemoveCourse(BaseId id) : ICommand
    {
    }
}
