using Learnix.Domain.ValueObjects;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User
{
    public record AddUser(BaseId id, UserName userName, Password password, Email email, bool isConfirmed) : ICommand
    {
    }
}
