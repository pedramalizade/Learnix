using Learnix.Application.Exceptions;
using Learnix.Domain.Repositories.CourseManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class RemoveCourseHandler : ICommandHandler<RemoveCourse>
    {
        private readonly ICourseRepository _courseRepository;

        public RemoveCourseHandler(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task HandleAsync(RemoveCourse command)
        {
            var course = await _courseRepository.GetAsync(command.id);
            if (course == null)
            {
                throw new CourseNotFoundException();
            }

            await _courseRepository.RemoveAsync(course);
        }
    }
}
