using MediatrLibTest.Domain.Entities;

namespace MediatrLibTest.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<int> AddAsync(User user, CancellationToken cancellationToken);
        Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task UpdateAsync(User user, CancellationToken cancellationToken);
        Task<IEnumerable<User>> GetUsersAsync(CancellationToken cancellationToken);
    }
}