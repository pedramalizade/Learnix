using Learnix.Application.Exceptions;
using Learnix.Application.Services;
using Learnix.Domain.Factories.UserManagement;
using Learnix.Domain.Repositories.UserManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.User.Handlers
{
    public class AddUserHandler : ICommandHandler<AddUser>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserFactory _userFactory;
        private readonly IUserReadModelService _userReadModelService;

        public AddUserHandler(IUserRepository userRepository, IUserFactory userFactory, IUserReadModelService userReadModelService)
        {
            _userRepository = userRepository;
            _userFactory = userFactory;
            _userReadModelService = userReadModelService;
        }

        public async Task HandleAsync(AddUser command)
        {
            if(await _userReadModelService.IsUserExistByEmail(command.email))
            {
                throw new UsersWithInputEmailExistsException();
            }

            var user = _userFactory.Create(command.id, command.userName, command.password, command.email, command.isConfirmed);
            await _userRepository.AddAsync(user);
        }
    }
}
