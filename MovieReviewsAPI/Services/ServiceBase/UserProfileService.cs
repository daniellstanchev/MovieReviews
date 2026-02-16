using Data.Repositories.IRepositories;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUserProfileRepository _profileRepository;

        public UserProfileService(IUserProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public async Task<UserProfile?> GetByIdAsync(int id) => await _profileRepository.GetByIdAsync(id);

        public async Task<UserProfile> CreateAsync(UserProfile profile)
        {
            await _profileRepository.AddAsync(profile);
            await _profileRepository.SaveChangesAsync();
            return profile;
        }

        public async Task UpdateAsync(UserProfile profile)
        {
            _profileRepository.Update(profile);
            await _profileRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var profile = await _profileRepository.GetByIdAsync(id);
            if (profile != null)
            {
                _profileRepository.Remove(profile);
                await _profileRepository.SaveChangesAsync();
            }
        }
    }
}
