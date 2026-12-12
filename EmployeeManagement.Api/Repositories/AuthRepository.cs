using Dapper;
using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.RepositoryContracts;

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
                @"SELECT * FROM Users WHERE Email = @Email",
                new { Email = email }
            );

            return user;
        }

        // Register new user
        public async Task<User?> RegisterUser(User user)
        {
            using var connection = _sqlConnection.CreateConnection();

            var createdUser = await connection.QuerySingleAsync<User>(
                @"INSERT INTO dbo.Users (Email,PasswordHash)
                 OUTPUT INSERTED.UserId, INSERTED.Email,
                 INSERTED.PasswordHash, INSERTED.CreatedAt
                 VALUES (@Email, @PasswordHash)",
                new
                {
                    user.Email,
                    user.PasswordHash
                }
            );
            return createdUser;
        }
    }
}