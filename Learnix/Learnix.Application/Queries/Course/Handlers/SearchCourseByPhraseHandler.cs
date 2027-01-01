using Learnix.Application.Dtos;
using Learnix.Application.Services;
using LearnixWithDDD.Shared.Abstraction.Queries;

namespace Learnix.Application.Queries.Course.Handlers
{
    public class SearchCourseByPhraseHandler : IQueryHandler<SearchCourseByPhrase, IEnumerable<CourseDto>>
    {
        private readonly ICourseReadModelService _courseReadModelService;

        public SearchCourseByPhraseHandler(ICourseReadModelService courseReadModelService)
        {
            _courseReadModelService = courseReadModelService;
        }

        public async Task<IEnumerable<CourseDto>> HandleAsync(SearchCourseByPhrase query)
        {
            return (await _courseReadModelService.SearchCourses(query.SearchPhrase)).Select(c => c.ToDto()).ToList();   
        }
    }
}
