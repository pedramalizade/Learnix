using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Repositories.CourseManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Infrastructure.Ef.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        public Task AddAsync(Course entity)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Course>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<Course> GetAsync(BaseId id)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(Course entity)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Course entity)
        {
            throw new NotImplementedException();
        }
    }
}
