using EmployeesApi.Models;

namespace EmployeesApi.Repository
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();

        Task<Employee> AddEmployeeAsync(Employee employee);

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<Employee?> UpdateEmployeeAsync(int id, Employee employee);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
