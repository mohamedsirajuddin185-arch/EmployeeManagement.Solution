using Dapper;
using System.Data;
using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.Repositories;
using EmployeesManagement.Api.RepositoryContracts;

namespace EmployeesManagement.Api.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly SqlConnectionFactory _sqlConnection;

        public EmployeeRepository(SqlConnectionFactory sqlConnection)
        {
            _sqlConnection = sqlConnection;
        }

        public async Task<Employee> CreatEmployee(Employee employee)
        {
            using var connection = _sqlConnection.CreateConnection();

            await connection.ExecuteAsync(
               "CreateEmployee",
               new
               {
                   employee.EmployeeId,
                   employee.Name,
                   employee.Email,
                   employee.Role,
                   employee.Salary
               },
               commandType:CommandType.StoredProcedure
            );
            return employee;
        } 

        public async Task<bool> DeleteEmployee(Guid id)
        {
            using var connection = _sqlConnection.CreateConnection();

            var rowAffected = await connection.ExecuteAsync(
                "DeleteEmployee",
                new
                {
                    EmployeeId = id
                },
                commandType: CommandType.StoredProcedure
                );
            return rowAffected > 0;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            //creat DB Connection
            using var connection = _sqlConnection.CreateConnection();

            //execute the storedProcedure
            var employees = await connection.QueryAsync<Employee>(
               "GetAllEmployees",
               commandType : CommandType.StoredProcedure
                );
            return employees;
        }

       

        public async Task<Employee?> GetEmployeeById(Guid id)
        {
            using var connection = _sqlConnection.CreateConnection();

            var employee = await connection.QueryFirstOrDefaultAsync<Employee>(
                "GetAllEmployeeById",

                //Employeeid will passes to storedProcedure
                new
                {
                    EmployeeId = id
                },
                commandType:CommandType.StoredProcedure
                );
            return employee;
        }

        public async Task<Employee> UpdateEmployee(Employee employee, Guid id)
        {
            using var connection = _sqlConnection.CreateConnection();

            await connection.ExecuteAsync(
                "UpdateEmployee",
                new
                {
                    EmployeeId = id,
                    employee.Name,
                    employee.Email,
                    employee.Role,
                    employee.Salary
                },
                commandType: CommandType.StoredProcedure
                );
            return employee;
        }
        public async Task<Employee?> GetEmployeeByEmail(string email)
        {
            using var connection = _sqlConnection.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<Employee>(
              "GetEmployeeByEmail",
              new
              {
                  Email = email
              },
              commandType: CommandType.StoredProcedure
            );
        }
    }
}
