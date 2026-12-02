
using Microsoft.AspNetCore.Mvc;
using MoviePlanet.Application.DTOs.Auth;
using MoviePlanet.Application.Interfaces;

namespace MoviePlanet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(error => error.Description);

                return BadRequest(new
                {
                    message = "No se pudo registrar el usuario.",
                    errors
                });
            }

            return Ok(new
            {
                message = "Usuario registrado correctamente."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Correo o contraseña incorrectos."
                });
            }

            return Ok(result);
        }

    }
}
