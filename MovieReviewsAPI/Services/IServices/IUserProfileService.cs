using Entities;

namespace Services.IServices
{
    public interface IUserProfileService
    {
        Task<UserProfile?> GetByIdAsync(int id);
        Task<UserProfile> CreateAsync(UserProfile profile);
        Task UpdateAsync(UserProfile profile);
        Task DeleteAsync(int id);
    }
}
