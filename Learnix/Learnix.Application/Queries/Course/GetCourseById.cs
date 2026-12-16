using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course
{
    public class GetCourseById : IQuery<CourseDto>
    {
        public Guid CourseId { get; set; }

    }
}
