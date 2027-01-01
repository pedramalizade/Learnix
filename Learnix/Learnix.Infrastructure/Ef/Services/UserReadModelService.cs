using Learnix.Application.Models.UserManagement;
using Learnix.Application.Services;
using Learnix.Infrastructure.Ef.Context;
using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Services
{
    public class UserReadModelService : IUserReadModelService
    {
        private readonly ReadDbContext _context;

        public UserReadModelService(ReadDbContext context)
        {
            _context = context;
        }

        public async Task<UserReadModel> GetUserById(Guid id)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<UserReadModel>> GetUsers()
        {
            return await _context.Users.AsNoTracking().ToListAsync();
        }

        public async Task<bool> IsUserExistByEmail(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
