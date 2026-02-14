using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.DTOs
{
    public class CreateEmployeDTO
    {
        public string first_name { get; set; } = string.Empty;
        public string last_name { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string? phone { get; set; }
        public string job_title { get; set; } = string.Empty;
        public decimal salary { get; set; }
        public DateOnly hire_date { get; set; }
    }
}
