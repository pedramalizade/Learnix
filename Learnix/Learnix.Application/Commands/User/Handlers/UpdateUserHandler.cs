using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class UpdateUserHandler : ICommandHandler<UpdateUser>
    {
        public Task HandleAsync(UpdateUser command)
        {
            throw new NotImplementedException();
        }
    }
}
