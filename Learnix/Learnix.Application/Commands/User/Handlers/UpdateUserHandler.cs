using Learnix.Application.Exceptions;
using Learnix.Domain.Factories.UserManagement;
using Learnix.Domain.Repositories.UserManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class UpdateUserHandler : ICommandHandler<UpdateUser>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserFactory _userFactory;

        public UpdateUserHandler(IUserRepository userRepository, IUserFactory userFactory)
        {
            _userRepository = userRepository;
            _userFactory = userFactory;
        }

        public async Task HandleAsync(UpdateUser command)
        {
            var user = await _userRepository.GetAsync(command.id);
            if (user == null)
            {
                throw new UserNotFoundException();
            }

            user = _userFactory.Create(user.Id, command.userName, command.password, command.email, command.isConfirmed);
            await _userRepository.UpdateAsync(user);
        }
    }
}
