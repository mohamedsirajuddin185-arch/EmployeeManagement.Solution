namespace EmployeesManagement.Api.DTOs
{
    public class AuthResponseDTO
    {
         public Guid UserId { get; set; }
        public string? Email { get; set; } = string.Empty;
        public string? Token { get; set; } = string.Empty;
    }
}
