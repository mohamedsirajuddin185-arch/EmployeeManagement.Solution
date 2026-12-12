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
   
        public AuthController(IAuthService authService,ILogger<AuthController> logger)
        {
            _authService = authService;
        }

        //Register API
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDTO userDTO)
        {
            try
            {
                var result = await _authService.RegisterUser(userDTO);

                return Ok(result);
            }
            catch(Exception)
            { 
                return StatusCode(500,
                    new
                    {
                        Message ="Something went wrong while registeringuser."
                    }
                );
            }
           
        }

        //Login API
        [HttpPost("login")] 
        public async Task<IActionResult> Login(LoginUserDTO userDTO)
        {
            try
            {
                var result = await _authService.LoginUser(userDTO);

                return Ok(result);
            }
            catch(Exception)
            {
                return StatusCode(500,
                   new
                   {
                       Message ="Someting went wrong while logging in."
                   }
                );
            }
         
        }
    }
}
