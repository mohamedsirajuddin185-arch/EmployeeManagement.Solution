using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EmployeesManagement.Api.ConnectionSql
{
    public class SqlConnectionFactory
    {
        private readonly string? _connectionstring;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("DefaultConnection");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionstring);
        }
    }
}