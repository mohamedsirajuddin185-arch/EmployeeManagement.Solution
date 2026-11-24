using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.ServiceContracts;

//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesManagement.Api.Controllers
{
    [ApiController]
    [Route("api/employee")]

    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeServices _employeeServices;

        public EmployeesController(IEmployeeServices employeeServices)
        {
            _employeeServices = employeeServices;
        }

        //GETAllEmployee: api/emplpyee
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employee = await _employeeServices.GetAllEmployees();

            return Ok(employee);
        }

        //GetById: api/employee/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var employee = await _employeeServices.GetEmployeeById(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }


        //CREATE:api/employee/{employee} 
        [HttpPost]
        public async Task<IActionResult> CreatEmployee(Employee employee)
        {
           
            Employee? exictingEmployee = await _employeeServices.GetEmployeeByEmail(employee.Email!);

            if(exictingEmployee != null)
            {
                return BadRequest("Email already registered");
            }

            var creatEmployee = await _employeeServices.CreateEmployee(employee);
            
            if(creatEmployee != null)
            {
                return Ok(creatEmployee);
            }

            return BadRequest("Employee request can't be null");
        }

        //UPDATE: api/employee/{id, employee}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, Employee employee)
        {
            employee.EmployeeId = id;

            var updatedEmployee = await _employeeServices.UpdateEmployee(employee, id);

            if (updatedEmployee == null)
                return NotFound();

            return Ok(updatedEmployee);
        
        }
        
        // DELETE: api/employees/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            var existingEmp = await _employeeServices.GetEmployeeById(id);

            if (existingEmp == null)
            {
                return NotFound(new{message = "Employee does't exists"});
            }
            if(id == Guid.Empty)
            {
                return Conflict("Guid cant be empty");
            }

            var deleted = await _employeeServices.DeleteEmployee(id);

            return Ok("Employee deleted successfully");

        }
        [HttpGet("email/{email}")]
        public async Task<IActionResult>GetEmployeeByEmail(string email)
        {
            var employeeEmail = await _employeeServices.GetEmployeeByEmail(email);

            return Ok(employeeEmail);
        }


    }
}
