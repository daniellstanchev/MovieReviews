using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Services.IServices;

namespace Services.ServiceBase
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly ISeriesRepository _seriesRepository;
        private readonly IConfiguration _config;

        public AccountService(IAccountRepository accountRepository, IGenreRepository genreRepository,
            IMovieRepository movieRepository, IConfiguration config, ISeriesRepository seriesRepository)
        {
            _accountRepository = accountRepository;
            _genreRepository = genreRepository;
            _movieRepository = movieRepository;
            _config = config;
            _seriesRepository = seriesRepository;
        }

        public async Task<Account?> GetByIdAsync(int id) => await _accountRepository.GetByIdAsync(id);

        public async Task<Account?> GetWithProfileAsync(int id) => await _accountRepository.GetAccountWithProfileAsync(id);

        public async Task<Account> CreateAsync(Account account)
        {
            await _accountRepository.AddAsync(account);
            await _accountRepository.SaveChangesAsync();
            return account;
        }
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existing = (await _accountRepository
                .FindAsync(a => a.Username == request.Username))
                .FirstOrDefault();

            if (existing != null)
                return new AuthResponse { Success = false, Message = "Username is existing already!" };

            var passwordHash = HashPassword(request.Password);

            var account = new Account
            {
                Username = request.Username,
                PasswordHash = passwordHash,
                Role = "User",
                User = new UserProfile
                {
                    FirstName = request.UserData.FirstName,
                    LastName = request.UserData.LastName,
                    Birthday = request.UserData.Birthday,
                    Bio = request.UserData.Bio
                }
            };

            await _accountRepository.AddAsync(account);
            await _accountRepository.SaveChangesAsync();

            return new AuthResponse
            {
                Success = true,
                AccountId = account.Id,
                Username = account.Username,
                Message = "Registration is successful!",
                Token = GenerateJwtToken(account)
            };
        }
        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var account = (await _accountRepository
                .FindAsync(a => a.Username == request.Username))
                .FirstOrDefault();

            if (account == null)
                return new AuthResponse { Success = false, Message = "Please register first!" };

            if (!VerifyPassword(request.Password, account.PasswordHash))
                return new AuthResponse { Success = false, Message = "Incorrect password!" };

            return new AuthResponse
            {
                Success = true,
                AccountId = account.Id,
                Username = account.Username,
                Message = "Login successful!",
                Token = GenerateJwtToken(account)
            };
        }
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
        private string GenerateJwtToken(Account account)
        {
            var jwtConfig = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, account.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtConfig["Issuer"],
                audience: jwtConfig["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtConfig["ExpireMinutes"]!)),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<MessageResponse> AddInterestsByNamesAsync(int AccountId, UpdateInterestsDto dto)
        {
            var account = await _accountRepository.GetByIdWithGenresAsync(AccountId);
            if (account == null) return new MessageResponse { Success = false, Message = "Account not found!" };

            foreach (var genreName in dto.GenreNames)
            {
                Genre? genre = await _genreRepository.GetByNameAsync(genreName);
                if (genre == null)
                {
                    return new MessageResponse
                    {
                        Success = false,
                        Message = $"There are no movies with genre {genreName}!"
                    };
                }
                else if (!account.AccountGenres.Any(ag => ag.GenreId == genre.Id))
                {
                    account.AccountGenres.Add(new AccountGenre
                    {
                        AccountId = account.Id,
                        GenreId = genre.Id
                    });
                }
                else
                {
                    return new MessageResponse
                    {
                        Success = false,
                        Message = $"Genre {genre.Name} is already added!"
                    };
                }
            }
            await _accountRepository.SaveChangesAsync();
            return new MessageResponse { Success = true, Message = "Interests added successfully!" };
        }
        public async Task<MessageResponse> RemoveInterestsByNamesAsync(int accountId, UpdateInterestsDto dto)
        {
            var account = await _accountRepository.GetByIdWithGenresAsync(accountId);
            if (account == null) return new MessageResponse { Success = false, Message = "Account not found!" };

            foreach (var genreName in dto.GenreNames)
            {
                Genre? genre = await _genreRepository.GetByNameAsync(genreName);
                if (genre == null)
                {
                    return new MessageResponse
                    {
                        Success = false,
                        Message = $"There are no movies with genre {genreName}!"
                    };
                }
                var ag = account.AccountGenres.FirstOrDefault(x => x.GenreId == genre.Id);
                if (ag != null)
                {
                    account.AccountGenres.Remove(ag);
                }
                else
                {
                    return new MessageResponse
                    {
                        Success = false,
                        Message = $"Genre {genre.Name} is not existing in interests!"
                    };
                }
            }

            await _accountRepository.SaveChangesAsync();
            return new MessageResponse { Success = true, Message = "Interests removed successfully!" };
        }
        public async Task<MessageResponse> ChangeUsernameAsync(int accountId, ChangeUsernameDto dto)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return new MessageResponse { Success = false, Message = "Account not found!" };

            if (account.Username == dto.NewUsername) return new MessageResponse
            {
                Success = false,
                Message = "Please enter a new username!"
            };

            account.Username = dto.NewUsername;
            await _accountRepository.SaveChangesAsync();
            return new MessageResponse { Success = true, Message = "Username changed successfully!" };
        }
        public async Task<MessageResponse> ChangePasswordAsync(int accountId, ChangePasswordDto dto)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return new MessageResponse { Success = false, Message = "Account not found!" };

            if (!VerifyPassword(dto.OldPassword, account.PasswordHash))
                return new MessageResponse { Success = false, Message = "Incorrect password!" };
            if (VerifyPassword(dto.OldPassword, dto.NewPassword))
                return new MessageResponse { Success = false, Message = "Please enter a new password!" };

            account.PasswordHash = HashPassword(dto.NewPassword);

            await _accountRepository.SaveChangesAsync();
            return new MessageResponse { Success = true, Message = "Password changed successfully!" };
        }
        public async Task<MessageResponse> DeleteAccountAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return new MessageResponse { Success = false, Message = "Account not found!" };

            _accountRepository.Remove(account);
            await _accountRepository.SaveChangesAsync();
            return new MessageResponse { Success = true, Message = "Account deleted successfully!" };
        }
        public async Task<List<Movie>> GetSuggestedMoviesAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdWithGenresAsync(accountId);
            if (account == null) return new List<Movie>();

            List<int> interestedGenres = account.AccountGenres.Select(ag => ag.GenreId).ToList();

            return await _movieRepository.GetMoviesByGenresAsync(interestedGenres);
        }

        public async Task<List<Series>> GetSuggestedSeriesAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdWithGenresAsync(accountId);
            if (account == null) return new List<Series>();

            List<int> interestedGenres = account.AccountGenres.Select(ag => ag.GenreId).ToList();

            return await _seriesRepository.GetSeriesByGenresAsync(interestedGenres);
        }
    }
}
