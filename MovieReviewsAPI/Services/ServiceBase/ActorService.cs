using Data.Repositories.IRepositories;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class ActorService : IActorService
    {
        private readonly IActorRepository _actorRepository;

        public ActorService(IActorRepository actorRepository)
        {
            _actorRepository = actorRepository;
        }

        public async Task<IEnumerable<Actor>> GetAllAsync() => await _actorRepository.GetAllAsync();

        public async Task<Actor?> GetByIdAsync(int id) => await _actorRepository.GetByIdAsync(id);

        public async Task<Actor?> GetDetailsAsync(int id) => await _actorRepository.GetActorWithMoviesAsync(id);

        public async Task<Actor> CreateAsync(Actor actor)
        {
            await _actorRepository.AddAsync(actor);
            await _actorRepository.SaveChangesAsync();
            return actor;
        }

        public async Task UpdateAsync(Actor actor)
        {
            _actorRepository.Update(actor);
            await _actorRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actor = await _actorRepository.GetByIdAsync(id);
            if (actor != null)
            {
                _actorRepository.Remove(actor);
                await _actorRepository.SaveChangesAsync();
            }
        }
    }
}
