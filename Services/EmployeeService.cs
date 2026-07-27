using EmployeesApi.DTOs;
using EmployeesApi.Models;
using EmployeesApi.Repository;

namespace EmployeesApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Employee> AddEmployeeAsync(CreateEmployeeDto dto)
        {
            Employee employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Address = dto.Address,
                Department = dto.Department,
                Designation = dto.Designation,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate
            };


            return await _employeeRepository.AddEmployeeAsync(employee);
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetEmployeeByIdAsync(id);
        }

        public async Task<Employee?> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto)
        {
            Employee employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Address = dto.Address,
                Department = dto.Department,
                Designation = dto.Designation,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate,
                IsActive = dto.IsActive
            };


            return await _employeeRepository.UpdateEmployeeAsync(id, employee);
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteEmployeeAsync(id);
        }
    }
}
