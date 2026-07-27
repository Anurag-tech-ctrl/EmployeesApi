using EmployeesApi.DTOs;
using EmployeesApi.Models;

namespace EmployeesApi.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmployeesAsync();


        Task<Employee> AddEmployeeAsync(CreateEmployeeDto dto);

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<Employee?> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
