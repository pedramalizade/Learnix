using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class AddUserHandler : ICommandHandler<AddUser>
    {
        public Task HandleAsync(AddUser command)
        {
            throw new NotImplementedException();
        }
    }
}
