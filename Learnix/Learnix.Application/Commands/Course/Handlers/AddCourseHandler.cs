using Learnix.Application.Exceptions;
using Learnix.Application.Services;
using Learnix.Domain.Factories.CourseManagement;
using Learnix.Domain.Repositories.CourseManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class AddCourseHandler : ICommandHandler<AddCourse>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICourseFactory _courseFactory;
        private readonly ICourseReadModelService _courseReadModelService;

        public AddCourseHandler(ICourseRepository courseRepository, ICourseFactory courseFactory, ICourseReadModelService courseReadModelService)
        {
            _courseRepository = courseRepository;
            _courseFactory = courseFactory;
            _courseReadModelService = courseReadModelService;
        }

        public async Task HandleAsync(AddCourse command)
        {
            if (await _courseReadModelService.IsCourseExistsByName(command.title))
            {
                throw new CourseWithInputNameExistsException();
            }

            var course = _courseFactory.Create(command.id, command.title, command.description, command.isFree, command.price, command.instructorId);
            await _courseRepository.AddAsync(course);
        }
    }
}
