using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course
{
    public class SearchCourseByPhrase : IQuery<IEnumerable<CourseDto>>
    {
        public string SearchPhrase { get; set; }
    }
}
