namespace ClassLibrary.DTOs
{
    //
    // DTO ROLE
    // ---------
    // DTOs define the SHAPE of data sent to or received from clients.
    //
    // DTOs:
    // - Do NOT reference EF Core
    // - Do NOT match the database exactly
    // - Protect internal fields from being exposed(easier to hack if they are known)
    //
    // Think of DTOs as your API contract.
    //

    public class EmployeDTO
    {
        public Guid employee_id { get; set; }

        public string first_name { get; set; } = string.Empty;

        public string last_name { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string? phone { get; set; }              // ✅ Changed to string?

        public string? job_title { get; set; }          // ✅ Changed to string?

        public decimal? salary { get; set; }            // ✅ Changed to decimal?

        public DateOnly hire_date { get; set; }

        public bool is_active { get; set; }

        public DateTime created_at { get; set; }

        public DateTime? updated_at { get; set; }       // ✅ Changed to DateTime?
    }
}
