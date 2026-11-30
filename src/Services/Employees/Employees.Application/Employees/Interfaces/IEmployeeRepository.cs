using Employees.Domain.Entities;

namespace Employees.Application.Employees.Interfaces;

public interface IEmployeeRepository 
{
    Task<Employee> AddAsync(Employee employee);
    Task<Employee?> GetByIdAsync(Guid id);
    Task<List<Employee>> GetAllAsync();
    Task<Employee> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> PersonalNumberExistsAsync(string personalNumber, Guid? exceptId = null);
    Task<bool> EmailExistsAsync(string email, Guid? exceptId = null);
}