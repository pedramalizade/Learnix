using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class RemoveCourseHandler : ICommandHandler<RemoveCourse>
    {
        public Task HandleAsync(RemoveCourse command)
        {
            throw new NotImplementedException();
        }
    }
}
