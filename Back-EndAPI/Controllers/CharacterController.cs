using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;

//
// CONTROLLER ROLE
// ----------------
// Controllers are the "front door" of your backend.
// They receive HTTP requests, call services to do the work,
// and translate results into HTTP responses.
//
// Controllers should be THIN:
// - No database logic
// - No business rules
// - No data transformation logic
//

[ApiController] // Enables automatic model validation & API behavior
[Route("api/employees")] // Base route for this controller
public class EmployeeController : ControllerBase
{
    // Service that contains the business/data logic
    private readonly EmployeeService _employeService;

    // Constructor Injection:
    // ASP.NET gives us EmployeeService automatically via Dependency Injection
    public EmployeeController(EmployeeService employeService)
    {
        _employeService = employeService;
    }

    // GET: api/employees/Employee
    // Returns a list of employees to the client
    [HttpGet("Employee")]
    public async Task<ActionResult<List<EmployeDTO>>> GetEmployees()
    {
        // Ask the service for employee data
        var employe = await _employeService.GetEmployeeAsync();  // ✅ No parameter

        // Return HTTP 200 OK with JSON data
        return Ok(employe);
    }

    // GET: api/employees/{id}
    // Returns a single employee by ID
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeDTO>> GetEmployeeById(Guid id)
    {
        var employee = await _employeService.GetEmployeeByIdAsync(id);

        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    // POST: api/employees/new/employee
    // Creates a new employee
    [HttpPost("new/employee")]
    public async Task<ActionResult<EmployeDTO>> CreateEmploye(CreateEmployeDTO newEmployee)
    {
        var createdEmployee = await _employeService.CreateEmployeeAsync(newEmployee);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.employee_id }, createdEmployee);
    }

    // PUT: api/employees/{id}
    // Updates an existing employee
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EmployeDTO>> UpdateEmploye(Guid id, CreateEmployeDTO updatedEmploye)
    {
        var employe = await _employeService.UpdateEmployeeAsync(id, updatedEmploye);

        if (employe is null)
        {
            return NotFound();
        }

        return Ok(employe);
    }

    // DELETE: api/employees/{id}
    // Deletes an employee
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteEmploye(Guid id)
    {
        var result = await _employeService.DeleteEmployeeAsync(id);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
