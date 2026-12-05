namespace EmployeesManagement.Api.DTOs
{
    //send employee Data to Postman
    public class EmployeeResponseDTO
    {
        public Guid EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public decimal Salary { get; set; }
    }
}
