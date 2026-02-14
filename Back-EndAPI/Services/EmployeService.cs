using ClassLibrary.DTOs;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

//
// SERVICE ROLE
// -------------
// Services contain BUSINESS LOGIC and DATA ACCESS.
// Controllers should never talk directly to the database.
//
// Services:
// - Decide WHAT data to fetch
// - Decide HOW data is shaped
// - Return DTOs (safe for UI)
//
// This keeps controllers simple and testable.
//

public class EmployeeService
{
    // Database context injected via Dependency Injection
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    // Returns employees as DTOs (not entities)
    public async Task<List<EmployeDTO>> GetEmployeeAsync()  // ✅ No parameter
    {
        // Query the database and PROJECT directly into DTOs
        // EF Core generates optimized SQL that selects only needed columns
        return await _db.Employe
            .Select(e => new EmployeDTO
            {
                employee_id = e.Id,
                first_name = e.FirstName,
                last_name = e.LastName,
                email = e.Email,
                phone = e.Phone,  
                job_title = e.JobTitle,
                salary = e.Salary,
                hire_date = e.HireDate,
                is_active = e.IsActive,
                created_at = e.CreatedAt,
                updated_at = e.UpdatedAt  // ✅ Removed cast
            })
            .ToListAsync();
    }

    // Example: SAME DATA, but using raw SQL instead of EF LINQ
    // This is for learning / reference purposes
    public async Task<List<EmployeDTO>> GetEmployesSqlAsync()
    {
        var results = new List<EmployeDTO>();

        // Get the raw database connection EF is using
        using var conn = _db.Database.GetDbConnection();
        await conn.OpenAsync();

        // Create a SQL command
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT employee_id, first_name, last_name, email, phone, job_title, 
                   salary, hire_date, is_active, created_at, updated_at
            FROM employee
        """;

        // Execute query and read results
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new EmployeDTO
            {
                employee_id = reader.GetGuid(0),                                    
                first_name = reader.GetString(1),                                   
                last_name = reader.GetString(2),                                    
                email = reader.GetString(3),                                       
                phone = reader.IsDBNull(4) ? null : reader.GetString(4),           // ✅ Added null check
                job_title = reader.IsDBNull(5) ? null : reader.GetString(5),       // ✅ Added null check
                salary = reader.IsDBNull(6) ? null : reader.GetDecimal(6),         // ✅ Added null check
                hire_date = DateOnly.FromDateTime(reader.GetDateTime(7)),         
                is_active = reader.GetBoolean(8),                                
                created_at = reader.GetDateTime(9),                                
                updated_at = reader.IsDBNull(10) ? null : reader.GetDateTime(10)   // ✅ Added null check
            });
        }

        return results;
    }

    // Get a single employee by ID
    public async Task<EmployeDTO?> GetEmployeeByIdAsync(Guid id)
    {
        return await _db.Employe
            .Where(e => e.Id == id)
            .Select(e => new EmployeDTO
            {
                employee_id = e.Id,
                first_name = e.FirstName,
                last_name = e.LastName,
                email = e.Email,
                phone = e.Phone,
                job_title = e.JobTitle,
                salary = e.Salary,
                hire_date = e.HireDate,
                is_active = e.IsActive,
                created_at = e.CreatedAt,
                updated_at = e.UpdatedAt  // ✅ Removed cast
            })
            .FirstOrDefaultAsync();
    }

    // Create a new employee
    public async Task<EmployeDTO> CreateEmployeeAsync(CreateEmployeDTO newEmployee)
    {
        var employee = new EmployeEntity
        {
            Id = Guid.NewGuid(),
            FirstName = newEmployee.first_name,
            LastName = newEmployee.last_name,
            Email = newEmployee.email,
            Phone = newEmployee.phone,
            JobTitle = newEmployee.job_title,
            Salary = newEmployee.salary,
            HireDate = newEmployee.hire_date,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Employe.Add(employee);
        await _db.SaveChangesAsync();

        return new EmployeDTO
        {
            employee_id = employee.Id,
            first_name = employee.FirstName,
            last_name = employee.LastName,
            email = employee.Email,
            phone = employee.Phone,
            job_title = employee.JobTitle,
            salary = employee.Salary,
            hire_date = employee.HireDate,
            is_active = employee.IsActive,
            created_at = employee.CreatedAt,
            updated_at = employee.UpdatedAt  // ✅ Removed cast
        };
    }

    // Update an existing employee
    public async Task<EmployeDTO?> UpdateEmployeeAsync(Guid id, CreateEmployeDTO updatedEmployee)
    {
        var employee = await _db.Employe.FindAsync(id);
        if (employee == null) return null;

        employee.FirstName = updatedEmployee.first_name;
        employee.LastName = updatedEmployee.last_name;
        employee.Email = updatedEmployee.email;
        employee.Phone = updatedEmployee.phone;
        employee.JobTitle = updatedEmployee.job_title;
        employee.Salary = updatedEmployee.salary;
        employee.HireDate = updatedEmployee.hire_date;
        employee.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new EmployeDTO
        {
            employee_id = employee.Id,
            first_name = employee.FirstName,
            last_name = employee.LastName,
            email = employee.Email,
            phone = employee.Phone,
            job_title = employee.JobTitle,
            salary = employee.Salary,
            hire_date = employee.HireDate,
            is_active = employee.IsActive,
            created_at = employee.CreatedAt,
            updated_at = employee.UpdatedAt  // ✅ Removed cast
        };
    }

    // Delete an employee
    public async Task<bool> DeleteEmployeeAsync(Guid id)
    {
        var employee = await _db.Employe.FindAsync(id);
        if (employee == null) return false;

        _db.Employe.Remove(employee);
        await _db.SaveChangesAsync();
        return true;
    }
}
