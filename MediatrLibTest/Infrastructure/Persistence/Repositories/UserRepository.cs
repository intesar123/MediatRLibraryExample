using MediatrLibTest.Domain.Entities;
using MediatrLibTest.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediatrLibTest.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;

        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(User user, CancellationToken cancellationToken)
        {
            await _context.users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return user.Id;
        }

        public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.users.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<User>> GetUsersAsync(CancellationToken cancellationToken)
        {
            return await _context.users.ToListAsync(cancellationToken);
        }

        public async Task UpdateAsync(User user, CancellationToken cancellationToken)
        {
            _context.users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}