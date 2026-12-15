using Learnix.Application.Exceptions;
using Learnix.Domain.Repositories.UserManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class RemoveUserHandler : ICommandHandler<RemoveUser>
    {
        private readonly IUserRepository _userRepository;

        public RemoveUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task HandleAsync(RemoveUser command)
        {
            var user = await _userRepository.GetAsync(command.id);
            if (user == null)
            {
                throw new UserNotFoundException();
            }

            await _userRepository.RemoveAsync(user);
        }
    }
}
