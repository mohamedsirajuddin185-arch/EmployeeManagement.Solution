using EmployeesManagement.Api.DTOs;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.RepositoryContracts;
using EmployeesManagement.Api.ServiceContracts;
using Microsoft.AspNetCore.Identity;
using EmployeesManagement.Api.Authentication;

namespace EmployeesManagement.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly JwtTokenService _jwtTokenService;

        public AuthService(IAuthRepository authRepository,JwtTokenService jwtTokenService)
        {
            _authRepository = authRepository;
            _passwordHasher = new PasswordHasher<User>();
            _jwtTokenService = jwtTokenService;
        }

        public async Task<AuthResponseDTO> RegisterUser(RegisterUserDTO userDTO)
        {
            var existingUser = await _authRepository.GetUserByEmail(userDTO.Email);

            if (existingUser != null)
            {
                throw new Exception("Email already exists");
            }

            var user = new User
            {
                Email = userDTO.Email
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, userDTO.Password);

            var createdUser = await _authRepository.RegisterUser(user);

            return new AuthResponseDTO
            {
                UserId = createdUser.UserId,
                Email = createdUser.Email,
                Token = string.Empty
            };
            
        }


        public async Task<AuthResponseDTO> LoginUser(LoginUserDTO userDTO)
        {
            var user = await _authRepository.GetUserByEmail(userDTO.Email);
            if(user == null)
            {
                throw new Exception("Inavlid email or password");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                userDTO.Password
             );

            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid email or password");
            }

            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponseDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                Token = token
            };
        }

    }
}
