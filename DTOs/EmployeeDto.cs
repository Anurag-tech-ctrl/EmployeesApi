namespace EmployeesApi.DTOs
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Department { get; set; }

        public string? Designation { get; set; }

        public bool? IsActive { get; set; }
    }
}
