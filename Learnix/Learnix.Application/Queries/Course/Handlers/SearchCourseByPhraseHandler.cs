using Learnix.Application.Dtos;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course.Handlers
{
    public class SearchCourseByPhraseHandler : IQueryHandler<SearchCourseByPhrase, IEnumerable<CourseDto>>
    {
        public Task<IEnumerable<CourseDto>> HandleAsync(SearchCourseByPhrase query)
        {
            throw new NotImplementedException();
        }
    }
}
