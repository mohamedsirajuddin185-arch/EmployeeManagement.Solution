namespace EmployeesManagement.Api.DTOs
{
    //Receive updated employee data
    public class UpdateEmployeeDTO
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public decimal Salary { get; set; }
    }
}
