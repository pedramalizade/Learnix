using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class RemoveUserHandler : ICommandHandler<RemoveUser>
    {
        public Task HandleAsync(RemoveUser command)
        {
            throw new NotImplementedException();
        }
    }
}
