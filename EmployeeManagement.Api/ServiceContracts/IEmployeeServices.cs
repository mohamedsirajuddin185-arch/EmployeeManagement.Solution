
using EmployeesManagement.Api.Models;

namespace EmployeesManagement.Api.ServiceContracts
{
    public interface IEmployeeServices
    {
        //methods should be implement
        public Task<List<Employee>> GetAllEmployees();
        public Task<Employee?> GetEmployeeById(Guid? employeeId);
        public Task<Employee> CreateEmployee(Employee employee);
        public Task<Employee> UpdateEmployee(Employee employee,Guid employeeId);
        public Task<bool> DeleteEmployee(Guid? employeeId);
        public Task<Employee?> GetEmployeeByEmail(string email);
    }
}
