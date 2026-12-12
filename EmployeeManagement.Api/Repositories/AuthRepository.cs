using Dapper;
using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.RepositoryContracts;
using System.Data;

namespace EmployeesManagement.Api.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        //Constructor Dependency Injection
        private readonly SqlConnectionFactory _sqlConnection;

        public AuthRepository(SqlConnectionFactory sqlConnection)
        {
            _sqlConnection = sqlConnection;
        }

        // Find user by email
        public async Task<User?> GetUserByEmail(string email)
        {
            using var connection = _sqlConnection.CreateConnection();

            var user = await connection.QueryFirstOrDefaultAsync<User>(
               "GetUserByEmail",
                new
                { 
                    Email = email 
                },
                commandType:CommandType.StoredProcedure
            );

            return user;
        }

        // Register new user
        public async Task<User?> RegisterUser(User user)
        { 
            using var connection = _sqlConnection.CreateConnection();

            var createdUser = await connection.QuerySingleAsync<User>(
                "RegisterUser",
                new
                {
                    user.Email,
                    user.PasswordHash
                },
                commandType:CommandType.StoredProcedure
            );
            return createdUser;
        }
    }
}