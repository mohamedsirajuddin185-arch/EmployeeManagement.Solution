using Dapper;
using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.ServiceContracts;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;


namespace EmployeesManagement.Api.Services
{
    public class EmployeeService : IEmployeeServices
    {
        //private Feild
        private readonly SqlConnectionFactory _sqlConnection;
        private readonly ILogger<EmployeeService> _logger;

        //Constructor dependency injection
        public EmployeeService(SqlConnectionFactory sqlConnectionFactory, ILogger<EmployeeService> logger)
        {
            _sqlConnection = sqlConnectionFactory;
            _logger = logger;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            try
            {
                using var connection = _sqlConnection.CreateConnection();

                var employee = await connection.QueryAsync<Employee>(
                    "GetAllEmployees",
                    commandType: CommandType.StoredProcedure
                    );
                return employee.ToList();
            }
            catch(Exception ex)
            {
                //i will change it to logError its just for information
                _logger.LogInformation(ex.Message);
                throw;
            }
        }

        public async Task<Employee?> GetEmployeeById(Guid? employeeId)
        {
            try
            {
                using var connection = _sqlConnection.CreateConnection();

                return await connection.QueryFirstOrDefaultAsync<Employee>(
                    "GetEmployeeById",
                    new
                    {
                        EmployeeId = employeeId,
                    },
                    commandType: CommandType.StoredProcedure
                    );
            }catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw;
            }
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            try
            {
                using var connection = _sqlConnection.CreateConnection();

                await connection.ExecuteAsync(
                    "CreateEmployee",
                    new
                    {  
                        employee.Name,
                        employee.Email,
                        employee.Role,
                        employee.Salary
                    },
                    commandType: CommandType.StoredProcedure
                );

            }catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw;
            }
           
             return employee;
        }

        public async Task<Employee> UpdateEmployee(Employee employee, Guid employeeId)
        {
            try
            {
                employee.EmployeeId = employeeId;
                using var connection = _sqlConnection.CreateConnection();
                await connection.ExecuteAsync(
                    "UpdateEmployee",
                    new
                    {
                        employee.EmployeeId,
                        employee.Name,
                        employee.Email,
                        employee.Role,
                        employee.Salary
                    },
                    commandType: CommandType.StoredProcedure
                    );
                return employee;
            }
            catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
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
               
                using var connection = _sqlConnection.CreateConnection();

                var rowAffected = await connection.ExecuteAsync(
                      "DeleteEmployee",
                  new
                  {
                      EmployeeId = employeeId
                  },
                  commandType: CommandType.StoredProcedure
                  );
                return rowAffected > 0;
            }
            catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw;
            } 
        }

        public async Task<Employee?> GetEmployeeByEmail(string email)
        {
            try
            {
                using var connection = _sqlConnection.CreateConnection();
                var employeeEmail = await connection.QueryFirstOrDefaultAsync<Employee>(
                     "GetEmployeeByEmail",
                     new
                     {
                         Email = email,
                     },
                     commandType: CommandType.StoredProcedure
                     );
                return employeeEmail;

            }catch(Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw;
            }
          
        }
    }
}
