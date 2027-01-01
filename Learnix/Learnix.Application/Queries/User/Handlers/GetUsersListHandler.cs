using Learnix.Application.Dtos;
using Learnix.Application.Services;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User.Handlers
{
    public class GetUsersListHandler : IQueryHandler<GetUsersList, IEnumerable<UserDto>>
    {
        private readonly IUserReadModelService _userReadModelService;

        public GetUsersListHandler(IUserReadModelService userReadModelService)
        {
            _userReadModelService = userReadModelService;
        }

        public async Task<IEnumerable<UserDto>> HandleAsync(GetUsersList query)
        {
            return (await _userReadModelService.GetUsers()).Select(u => u.ToDto()).ToList();
        }
    }
}
