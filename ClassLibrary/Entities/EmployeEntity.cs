using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClassLibrary.Entities
{
    //
    // ENTITY ROLE
    // ------------
    // Entities represent DATABASE TABLES.
    //
    // Entities:
    // - Match the database schema exactly
    // - Use attributes for column mapping
    // - Are NOT safe to return to the frontend
    //
    // Changing this class usually means changing the database.
    //

    [Table("employee")] // 
    public class EmployeEntity
    {
        [Key]
        [Column("employee_id")]  
        public Guid Id { get; set; }

        [Column("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("job_title")]
        public string? JobTitle { get; set; }  

        [Column("salary")]
        public decimal? Salary { get; set; }  
        [Column("hire_date")]
        public DateOnly HireDate { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // Exists in the database but NOT exposed to the client
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
