using EmployeesManagement.Api.DTOs;
namespace EmployeesManagement.Api.ServiceContracts
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterUser(RegisterUserDTO userDTO);
        Task<AuthResponseDTO> LoginUser(LoginUserDTO userDTO);
    }
}
