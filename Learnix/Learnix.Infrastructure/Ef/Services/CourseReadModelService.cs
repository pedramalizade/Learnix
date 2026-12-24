using Learnix.Application.Services;
using Learnix.Infrastructure.Ef.Context;
using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Services
{
    public class CourseReadModelService : ICourseReadModelService
    {
        private readonly ReadDbContext _context;

        public CourseReadModelService(ReadDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsExistByName(string courseName)
        {
            return await _context.Courses.AnyAsync(c => c.Title.Contains(courseName));
        }
    }
}
