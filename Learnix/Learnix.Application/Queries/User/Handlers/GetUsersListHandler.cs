using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User.Handlers
{
    public class GetUsersListHandler : IQueryHandler<GetUsersList, IEnumerable<UserDto>>
    {
        public Task<IEnumerable<UserDto>> HandleAsync(GetUsersList query)
        {
            throw new NotImplementedException();
        }
    }
}
