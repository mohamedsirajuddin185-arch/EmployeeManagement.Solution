using Microsoft.Data.SqlClient;
namespace EmployeeManagement.WebAPI.SqlFactory;

public class SqlConnectionFactory
{
    private readonly string? _connectionString;
    //constructor 
    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection");//connection string
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
    //private readonly string? _connectionString;
    //public SqlConnectionFactory(IConfiguration configuration)
    //{
    //    _connectionString = configuration.GetConnectionString("DefaultConnection");
    //}
    //public SqlConnection CreatConnection()
    //{
    //    return new SqlConnection(_connectionString);
    //}
}