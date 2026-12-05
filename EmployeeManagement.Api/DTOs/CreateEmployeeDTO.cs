namespace EmployeesManagement.Api.DTOs
{
    //Receive new employee data 
    public class CreateEmployeeDTO
    {
       
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public decimal Salary { get; set; }
    }
}
