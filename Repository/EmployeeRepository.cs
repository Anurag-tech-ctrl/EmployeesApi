using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.Where(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.Where(x => x.IsDeleted == false).FirstOrDefaultAsync(x => x.EmployeeId == id);
        }

        public async Task<Employee?> UpdateEmployeeAsync(int id, Employee employee)
        {
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(x => x.EmployeeId == id);


            if (existingEmployee == null)
            {
                return null;
            }


            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.PhoneNumber = employee.PhoneNumber;
            existingEmployee.Gender = employee.Gender;
            existingEmployee.DateOfBirth = employee.DateOfBirth;
            existingEmployee.Address = employee.Address;
            existingEmployee.Department = employee.Department;
            existingEmployee.Designation = employee.Designation;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.JoiningDate = employee.JoiningDate;
            existingEmployee.IsActive = employee.IsActive;

            existingEmployee.UpdatedDate = DateTime.Now;


            await _context.SaveChangesAsync();


            return existingEmployee;
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(x => x.EmployeeId == id);


            if (employee == null)
            {
                return false;
            }


            employee.IsDeleted = true;
            employee.IsActive = false;
            employee.UpdatedDate = DateTime.Now;


            await _context.SaveChangesAsync();


            return true;
        }
    }
}
