using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User
{
    public record CreateUser(BaseId id, UserName userName, Password password, Email email, bool isConfirmed) : ICommand
    {
    }
}
