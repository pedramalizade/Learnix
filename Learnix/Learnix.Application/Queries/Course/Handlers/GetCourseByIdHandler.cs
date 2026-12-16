using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course.Handlers
{
    public class GetCourseByIdHandler : IQueryHandler<GetCourseById, CourseDto>
    {
        public Task<CourseDto> HandleAsync(GetCourseById query)
        {
            throw new NotImplementedException();
        }
    }
}
