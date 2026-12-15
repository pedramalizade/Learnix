using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class UpdateCourseHandler : ICommandHandler<UpdateCourse>
    {
        public Task HandleAsync(UpdateCourse command)
        {
            throw new NotImplementedException();
        }
    }
}
