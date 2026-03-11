using IdentityApi.Models;
using IdentityApi.Models.Dtos;
using IdentityApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace IdentityApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly JwtOptions _jwtOptions;
        private readonly AuthService _authService;

        public AccountController(IOptions<JwtOptions> jwtOptions, AuthService authService)
        {
            _jwtOptions = jwtOptions.Value;
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult login([FromBody] LoginDto login)
        {
            ResponseDto? results = new();
            try
            {
                return Ok(_authService.LoginAsync(login));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            
        }
    }
}
