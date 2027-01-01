using Learnix.Application.Models.CourseManagement;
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

        public async Task<CourseReadModel> GetCourseById(Guid id)
        {
            return await _context.Courses.SingleOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> IsCourseExistsByName(string courseName)
        {
            return await _context.Courses.AnyAsync(c => c.Title == courseName);
        }

        public async Task<IEnumerable<CourseReadModel>> SearchCourses(string searchPhrase)
        {
            return await _context.Courses.Where(c => c.Title.Contains(searchPhrase)).ToListAsync();
        }
    }
}
