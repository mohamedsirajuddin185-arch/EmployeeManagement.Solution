using EmployeesManagement.Api.DTOs;
using EmployeesManagement.Api.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesManagement.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        //Register API
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDTO userDTO)
        {
            var result = await _authService.RegisterUser(userDTO);

            return Ok(result);
        }

        //Login API
        [HttpPost("login")] 
        public async Task<IActionResult> Login(LoginUserDTO userDTO)
        {
            var result = await _authService.LoginUser(userDTO);

            return Ok(result);
        }
    }
}
