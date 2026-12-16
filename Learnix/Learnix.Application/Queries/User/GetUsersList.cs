using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User
{
    public class GetUsersList : IQuery<IEnumerable<UserDto>>
    {
    }
}
