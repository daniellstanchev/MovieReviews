using DTOs;
using Entities;

namespace Services.IServices
{
    public interface IAccountService
    {
        Task<Account?> GetByIdAsync(int id);
        Task<Account?> GetWithProfileAsync(int id);
        Task<Account> CreateAsync(Account account);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<MessageResponse> AddInterestsByNamesAsync(int AccountId, UpdateInterestsDto dto);
        Task<MessageResponse> RemoveInterestsByNamesAsync(int AccountId, UpdateInterestsDto dto);
        Task<MessageResponse> ChangeUsernameAsync(int accountId, ChangeUsernameDto dto);
        Task<MessageResponse> ChangePasswordAsync(int accountId, ChangePasswordDto dto);
        Task<MessageResponse> DeleteAccountAsync(int accountId);
        Task<List<Movie>> GetSuggestedMoviesAsync(int accountId);
        Task<List<Series>> GetSuggestedSeriesAsync(int accountId);
    }
}
