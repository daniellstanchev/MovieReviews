using Entities;

namespace Services.IServices
{
    public interface IActorService
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor?> GetByIdAsync(int id);
        Task<Actor?> GetDetailsAsync(int id);
        Task<Actor> CreateAsync(Actor actor);
        Task UpdateAsync(Actor actor);
        Task DeleteAsync(int id);
    }
}
