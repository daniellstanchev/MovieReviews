using Entities;

namespace Data.Repositories.IRepositories
{
    public interface IAccountRepository : IRepository<Account>
    {
        Task<Account?> GetAccountWithProfileAsync(int id);
        Task<Account?> GetByIdWithGenresAsync(int accountId);
    }
}
