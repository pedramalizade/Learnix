using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User
{
    public class GetUserById : IQuery<UserDto>
    {
        public Guid Id { get; set; }
    }
}
