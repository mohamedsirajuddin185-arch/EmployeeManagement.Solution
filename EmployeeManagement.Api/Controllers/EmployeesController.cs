using EmployeesManagement.Api.DTOs;
using EmployeesManagement.Api.Models;
using EmployeesManagement.Api.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesManagement.Api.Controllers
{
    //Attributes
    [Authorize]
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
        //HTTP Attribute: POST,CREATE,UPDATE,PUT,DELETE
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employee = await _employeeServices.GetAllEmployees();

            //mapping DTO
            var result = employee.Select(employee => new EmployeeResponseDTO
            {
                //properties or model
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Role = employee.Role,
                Salary = employee.Salary
            }
            ).ToList();
            return Ok(result);
        }

        //GetById: api/employee/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            //get all employee from database
            var employee = await _employeeServices.GetEmployeeById(id);

            //check employee is existing 
            if(employee == null)
            {
                return NotFound("Employee not Found");
            }
            var result =  new EmployeeResponseDTO
            {
                //properties or mapping
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Role = employee.Role,
                Salary = employee.Salary
            };
            return Ok(result);
        }

        
        //CREATE:api/employee/{employee} 
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDTO employeeDTO)
        {

            Employee? existingEmployee =
                await _employeeServices.GetEmployeeByEmail(employeeDTO.Email!);

            if (existingEmployee != null)
            {
                return BadRequest("Email already registered");
            }

            // DTO to Model Mapping
            var employee = new Employee
            {
                Name = employeeDTO.Name,
                Email = employeeDTO.Email,
                Role = employeeDTO.Role,
                Salary = employeeDTO.Salary
            };

            var createdEmployee =
                await _employeeServices.CreateEmployee(employee);

            //check null
            if(createdEmployee == null)
            {
                return BadRequest("Employee could not created");
            }
            //Response DTO model mapping
            var response = new EmployeeResponseDTO
            {
                EmployeeId = createdEmployee.EmployeeId,
                Name = createdEmployee.Name,
                Email = createdEmployee.Email,
                Role = createdEmployee.Role,
                Salary = createdEmployee.Salary
            };
                return Ok(createdEmployee);

        }


        //UPDATE: api/employee/{id, employee}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, UpdateEmployeeDTO employeeDTO)
        {
            //finding exicting employee
            var existingEmployee = await _employeeServices.GetEmployeeById(id);

            if(existingEmployee == null)
            {
                return NotFound("Employee not found ");

            }
            //updated employee model
            existingEmployee.Name = employeeDTO.Name;
            existingEmployee.Email = employeeDTO.Email;
            existingEmployee.Role = employeeDTO.Role;
            existingEmployee.Salary = employeeDTO.Salary;

            //saving updated employee
            var update = await _employeeServices.UpdateEmployee(existingEmployee,id);

            if (update == null)
            {
                return BadRequest("Employee update failed");
            }
            // returning updated employee 
            return Ok(update);
        }
        
        // DELETE: api/employees/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            //call delete service
            var deleted = await _employeeServices.DeleteEmployee(id);


            //check whether employee was deleted
            if (!deleted)
            {
                return NotFound("Employee not Found");
            }
            //return success response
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
