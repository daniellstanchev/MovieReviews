using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class AccountRepository : Repository<Account>, IAccountRepository
    {
        public AccountRepository(AppDbContext context) : base(context) { }

        public async Task<Account?> GetAccountWithProfileAsync(int id)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Reviews)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task<Account?> GetByIdWithGenresAsync(int accountId)
        {
            return await _context.Accounts
                .Include(a => a.AccountGenres)
                .ThenInclude(ag => ag.Genre)
                .FirstOrDefaultAsync(a => a.Id == accountId);
        }
    }
}
