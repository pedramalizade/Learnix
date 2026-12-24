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

        public async Task<bool> IdUserExistByEmail(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
