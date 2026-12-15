using Learnix.Domain.Factories.UserManagement;
using Learnix.Domain.Repositories.UserManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class AddUserHandler : ICommandHandler<AddUser>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserFactory _userFactory;

        public AddUserHandler(IUserRepository userRepository, IUserFactory userFactory)
        {
            _userRepository = userRepository;
            _userFactory = userFactory;
        }

        public async Task HandleAsync(AddUser command)
        {
            var user = _userFactory.Create(command.id, command.userName, command.password, command.email, command.isConfirmed);
            await _userRepository.AddAsync(user);
        }
    }
}
