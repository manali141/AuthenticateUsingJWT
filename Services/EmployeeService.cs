using AuthenticateUsingJWT.Data;
using AuthenticateUsingJWT.DTOs;
using AuthenticateUsingJWT.Models;
using AuthenticateUsingJWT.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace AuthenticateUsingJWT.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Employee> CreateAsync(EmployeeDto employeeDto)
        {
            var Employee = new Employee
            {
                Name = employeeDto.Name,
                Email = employeeDto.Email,
                Department = employeeDto.Department,
                Salary = employeeDto.Salary
            };
            _context.employees.Add(Employee);
            await _context.SaveChangesAsync();
            return Employee;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var emp = await _context.employees.FindAsync(id);
            if (emp == null) return false;
            _context.employees.Remove(emp);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.employees.ToListAsync();
        }

        public async Task<Employee> UpdateAsync(int id, EmployeeDto employeeDto)
        {
            var emp = await _context.employees.FindAsync(id);
            if(emp == null)
            {
                return null;
            }
            emp.Name = employeeDto.Name;
            emp.Email = employeeDto.Email;
            emp.Department = employeeDto.Department;
            emp.Salary = employeeDto.Salary;
            await _context.SaveChangesAsync();
            return emp;
        }
    }
}
