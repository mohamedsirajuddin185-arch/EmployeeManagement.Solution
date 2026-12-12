using EmployeesManagement.Api.Models;
namespace EmployeesManagement.Api.RepositoryContracts

{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<User?> RegisterUser(User user);
    }
}
