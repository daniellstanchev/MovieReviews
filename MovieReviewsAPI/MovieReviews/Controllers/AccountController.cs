using Microsoft.AspNetCore.Mvc;
using Services.IServices;
using DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        [Authorize]
        [HttpGet]
        public IActionResult GetProfile()
        {
            var user = HttpContext.User;

            var response = new
            {
                Username = user.Identity?.Name,
                AccountId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            };

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            AuthResponse response = await _accountService.RegisterAsync(request);
            if(response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            AuthResponse response = await _accountService.LoginAsync(request);
            if (!response.Success)
                return Unauthorized(response.Message);

            return Ok(response);
        }
        private int GetAccountId()
        {
            var accountIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (accountIdClaim == null)
            {
                throw new Exception("No AccountId in token");
            }
            return int.Parse(accountIdClaim.Value);
        }
        [Authorize]
        [HttpPost("add-interests")]
        public async Task<IActionResult> AddInterests([FromBody] UpdateInterestsDto dto)
        {
            MessageResponse response = await _accountService.AddInterestsByNamesAsync(GetAccountId(), dto);
            if (response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
        [Authorize]
        [HttpPost("remove-interests")]
        public async Task<IActionResult> RemoveInterests([FromBody] UpdateInterestsDto dto)
        {
            MessageResponse response = await _accountService.RemoveInterestsByNamesAsync(GetAccountId(), dto);
            if (response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
        [Authorize]
        [HttpPut("change-username")]
        public async Task<IActionResult> ChangeUsername([FromBody] ChangeUsernameDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            MessageResponse response = await _accountService.ChangeUsernameAsync(GetAccountId(), dto);
            if (response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            MessageResponse response = await _accountService.ChangePasswordAsync(GetAccountId(), dto);
            if (response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccount()
        {
            MessageResponse response = await _accountService.DeleteAccountAsync(GetAccountId());
            if (response.Success)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
    }
}
