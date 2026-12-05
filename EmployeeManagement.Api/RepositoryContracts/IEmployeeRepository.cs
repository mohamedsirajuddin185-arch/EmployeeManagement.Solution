using EmployeesManagement.Api.Models;

namespace EmployeesManagement.Api.RepositoryContracts
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(Guid id);
        Task<Employee> CreatEmployee(Employee employee);
        Task<Employee> UpdateEmployee(Employee employee, Guid id);
        Task<bool> DeleteEmployee(Guid id);
        Task<Employee?> GetEmployeeByEmail(string email);
    }
}
