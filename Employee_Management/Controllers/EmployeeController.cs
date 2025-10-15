using Employee_Management.DTO;
using Employee_Management.Model;
using Employee_Management.Repository;
using Employee_Management.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employees retrieved successfully",
                Data = employees
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found"
                });
            }

            return Ok(new ApiResponse<Employee>
            {
                Success = true,
                Message = "Employee retrieved successfully",
                Data = employee
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed"
                };

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    response.Errors.Add(error.ErrorMessage);
                }

                return BadRequest(response);
            }

            if (await _employeeRepository.EmailExistsAsync(employee.Email))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "An employee with this email already exists"
                });
            }

            var createdEmployee = await _employeeRepository.CreateEmployeeAsync(employee);

            return CreatedAtAction(nameof(GetEmployee), new { id = createdEmployee.EmployeeId },
                new ApiResponse<Employee>
                {
                    Success = true,
                    Message = "Employee created successfully",
                    Data = createdEmployee
                });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee ID mismatch"
                });
            }

            if (!ModelState.IsValid)
            {
                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed"
                };

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    response.Errors.Add(error.ErrorMessage);
                }

                return BadRequest(response);
            }

            if (!await _employeeRepository.EmployeeExistsAsync(id))
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found"
                });
            }

            if (await _employeeRepository.EmailExistsAsync(employee.Email, id))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "An employee with this email already exists"
                });
            }

            var updated = await _employeeRepository.UpdateEmployeeAsync(employee);

            if (!updated)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to update employee"
                });
            }

            return Ok(new ApiResponse<Employee>
            {
                Success = true,
                Message = "Employee updated successfully",
                Data = employee
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (!await _employeeRepository.EmployeeExistsAsync(id))
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found"
                });
            }

            var deleted = await _employeeRepository.DeleteEmployeeAsync(id);

            if (!deleted)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to delete employee"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee deleted successfully"
            });
        }
    }
}
