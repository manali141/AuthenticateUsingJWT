using AuthenticateUsingJWT.DTOs;
using AuthenticateUsingJWT.Models;

namespace AuthenticateUsingJWT.Services.Interface
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee> CreateAsync(EmployeeDto employeeDto);
        Task<Employee> UpdateAsync(int id, EmployeeDto employeeDto);
        Task<bool> DeleteAsync(int id);

    }
}
