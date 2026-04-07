using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Store.Data.Entities.IdentityEntities;
using Store.Services.HandleResponses;
using Store.Services.Services.UserService;
using Store.Services.Services.UserService.Dtos;
using System.Security.Claims;

namespace Store.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService; 
        private readonly UserManager<AppUser> _userManager;
        public AccountController(
            IUserService userService,
            UserManager<AppUser> userManager )
        {
            _userService = userService;
            _userManager = userManager;
        }

        [HttpPost]
        [Route("login")]
        public async Task <ActionResult<UserDto>> Login (LoginDto input)
        {
            var user = await _userService.LoginAsync(input);
            if(user is null)
                return Unauthorized(new CustomException(401));
            return Ok(user);
        }
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<UserDto>> Register (RegisterDto input)
        {
            var user = await _userService.RegisterAsync(input);
            if (user is null)
                return BadRequest(new CustomException(400, "Email address is in use"));
            return Ok(user);
        }
        [HttpGet]
        [Route("currentUser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var email = User?.FindFirstValue(ClaimTypes.Email);
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Unauthorized(new CustomException(401));
            return new UserDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email            
            };
        }
    }
}
