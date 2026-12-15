using Learnix.Application.Exceptions;
using Learnix.Domain.Factories.CourseManagement;
using Learnix.Domain.Repositories.CourseManagement;
using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class UpdateCourseHandler : ICommandHandler<UpdateCourse>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICourseFactory _courseFactory;

        public UpdateCourseHandler(ICourseRepository courseRepository, ICourseFactory courseFactory)
        {
            _courseRepository = courseRepository;
            _courseFactory = courseFactory;
        }

        public async Task HandleAsync(UpdateCourse command)
        {
            var course = await _courseRepository.GetAsync(command.id);
            if (course == null)
            {
                throw new CourseNotFoundException();
            }

            course =_courseFactory.Create(course.Id, command.title, command.description, command.isFree, command.price, command.instructorId);
        }
    }
}
