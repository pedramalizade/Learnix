using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User.Handlers
{
    public class GetUserByIdHandler : IQueryHandler<GetUserById, UserDto>
    {
        public Task<UserDto> HandleAsync(GetUserById query)
        {
            throw new NotImplementedException();
        }
    }
}
