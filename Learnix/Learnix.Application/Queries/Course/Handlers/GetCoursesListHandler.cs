using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course.Handlers
{
    public class GetCoursesListHandler : IQueryHandler<GetCoursesList, IEnumerable<CourseDto>>
    {
        public Task<IEnumerable<CourseDto>> HandleAsync(GetCoursesList query)
        {
            throw new NotImplementedException();
        }
    }
}
