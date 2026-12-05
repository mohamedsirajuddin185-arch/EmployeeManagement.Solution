using Dapper;
using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.ServiceContracts;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;
using EmployeesManagement.Api.RepositoryContracts;


namespace EmployeesManagement.Api.Services
{
    public class EmployeeService : IEmployeeServices
    {
        //private Feild
        private readonly IEmployeeRepository _repository;
        private readonly ILogger<EmployeeService> _logger;

        //Constructor dependency injection
        public EmployeeService(IEmployeeRepository repository, ILogger<EmployeeService> logger)
        {
            _repository = repository ;
            _logger = logger;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            try
            {
                var employees = await _repository.GetAllEmployees();//repository object reference

                return employees.ToList();
            }
            catch(Exception ex)
            {
                //i will change it to logError its just for information
                _logger.LogError(ex,"Error while getting all employees");
                throw;
            }
        }

        public async Task<Employee?> GetEmployeeById(Guid? employeeId)
        {
            try
            {
                if(employeeId == null)
                {
                    return null;
                }

                return await _repository.GetEmployeeById(employeeId.Value);
                   
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Error while getting employee by ID");
                throw;
            }
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            try
            {
               return await _repository.CreatEmployee(employee);
            }
            catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw;
            }
        }

        public async Task<Employee> UpdateEmployee(Employee employee, Guid employeeId)
        {
            try
            {
                employee.EmployeeId = employeeId;
                return await _repository.UpdateEmployee(employee, employeeId);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while Updating employee");
                throw;
            }
           
        }
        public async Task<bool> DeleteEmployee(Guid? employeeId)
        {
            try
            {
                if (employeeId == null)
                {
                    return false;//stop here

                }
                return await _repository.DeleteEmployee(employeeId.Value);
               
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while Deleting employee");
                throw;
            } 
        }

        public async Task<Employee?> GetEmployeeByEmail(string email)
        {
            try
            {
                return await _repository.GetEmployeeByEmail(email);

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while getting employee by email");
                throw;
            }
          
        }
    }
}
