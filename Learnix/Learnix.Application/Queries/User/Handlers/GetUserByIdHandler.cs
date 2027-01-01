using Learnix.Application.Dtos;
using Learnix.Application.Services;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.User.Handlers
{
    public class GetUserByIdHandler : IQueryHandler<GetUserById, UserDto>
    {
        private readonly IUserReadModelService _userReadModelService;

        public GetUserByIdHandler(IUserReadModelService userReadModelService)
        {
            _userReadModelService = userReadModelService;
        }

        public async Task<UserDto> HandleAsync(GetUserById query)
        {
            return (await _userReadModelService.GetUserById(query.Id)).ToDto();
        }
    }
}
