using Learnix.Application.Dtos;
using Learnix.Application.Services;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course.Handlers
{
    public class GetCourseByIdHandler : IQueryHandler<GetCourseById, CourseDto>
    {
        private readonly ICourseReadModelService _courseReadModelService;

        public GetCourseByIdHandler(ICourseReadModelService courseReadModelService)
        {
            _courseReadModelService = courseReadModelService;
        }

        public async Task<CourseDto> HandleAsync(GetCourseById query)
        {
            return (await _courseReadModelService.GetCourseById(query.CourseId)).ToDto();
        }
    }
}
