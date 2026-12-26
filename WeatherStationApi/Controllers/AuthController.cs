using WeatherStationApi.Dtos;
using WeatherStationApi.Repositories;
using WeatherStationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace WeatherStationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepo users;
        private readonly TokenService tokens;

        public AuthController(IUserRepo users, TokenService tokens)
        {
            this.users = users;
            this.tokens = tokens;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Wrong email or password");
            return Ok(new AuthResultDto { Token = tokens.Create(user), FullName = user.FullName, Role = user.Role });
        }
    }
}
