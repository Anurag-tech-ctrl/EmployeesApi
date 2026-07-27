namespace EmployeesApi.DTOs
{
    public class UpdateEmployeeDto
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Gender { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public string? Department { get; set; }

        public string? Designation { get; set; }

        public decimal? Salary { get; set; }

        public DateOnly? JoiningDate { get; set; }

        public bool? IsActive { get; set; }
    }
}
