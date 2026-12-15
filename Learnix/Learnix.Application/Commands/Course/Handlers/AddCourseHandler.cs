using LearnixWithDDD.Shared.Abstraction.Commands;

namespace Learnix.Application.Commands.Course.Handlers
{
    public class AddCourseHandler : ICommandHandler<AddCourse>
    {
        public Task HandleAsync(AddCourse command)
        {
            throw new NotImplementedException();
        }
    }
}
