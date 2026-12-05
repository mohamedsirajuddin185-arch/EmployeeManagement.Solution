using EmployeesManagement.Api.ConnectionSql;
using EmployeesManagement.Api.ServiceContracts;
using EmployeesManagement.Api.Services;
using EmployeesManagement.Api.RepositoryContracts;
using EmployeesManagement.Api.Repositories;
namespace EmployeeManagement.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<SqlConnectionFactory>();

            builder.Services.AddScoped<IEmployeeServices, EmployeeService>();

            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
