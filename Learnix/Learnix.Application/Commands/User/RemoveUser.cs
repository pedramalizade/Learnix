using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User
{
    public record RemoveUser(BaseId id) : ICommand
    {
    }
}
