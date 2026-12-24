using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Repositories.CourseManagement;
using Learnix.Domain.ValueObjects;
using Learnix.Infrastructure.Ef.Context;
using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly WriteDbContext _context;

        public CourseRepository(WriteDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Course entity)
        {
            await _context.Courses.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Course>> GetAll()
        {
            return await _context.Courses.Include("_courseAttendees").ToListAsync();
        }

        public async Task<Course> GetAsync(BaseId id)
        {
            return await _context.Courses.SingleOrDefaultAsync(u => u.Id == id);
        }

        public async Task RemoveAsync(Course entity)
        {
            _context.Courses.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course entity)
        {
            _context.Courses.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
