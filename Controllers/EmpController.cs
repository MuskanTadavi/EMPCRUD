using EMPCRUD.MODEL;
using EMPCRUD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EMPCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        private readonly IEmpservice _employeeService;

        public EmpController(IEmpservice employeeService)
        {
            _employeeService= employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(employee emp)
        {
            if (emp == null)
            {
                return BadRequest("Employee data is missing");
            }

            bool isCreated = await _employeeService.CreateEmpAsync(emp);

            if (!isCreated)
            {
                return BadRequest("Employee not created");
            }
            return Ok("Employee created successfully");

        }
       

        [HttpDelete("{empId}")]
        public async Task<IActionResult> DeleteEmployee(int empId)
        {
            if (empId <= 0)
                return BadRequest("Invalid employee id");

            bool isDeleted = await _employeeService.DeleteEmpAsync(empId);

            if (!isDeleted)
                return NotFound($"Employee with ID {empId} not found");

            return Ok("Employee deleted successfully");
        }



        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.getallemployeeAsync();

            if (employees == null || employees.Count == 0)
                return NoContent();  

            return Ok(employees);    
        }
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] employee emp)
        {
            if (emp == null)
                return BadRequest("Employee data is required");

            bool isUpdated = await _employeeService.UpdateEmpAsync(emp);

            if (!isUpdated)
                return NotFound("Employee not found or invalid data");

            return Ok(new
            {
                success = true,
                message = "Employee updated successfully"
            });
        }




    }
}
