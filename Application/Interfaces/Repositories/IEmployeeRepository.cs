using Application.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<(List<Employee> Items, int TotalRecords)> GetEmployeesAsync(EmployeeFilter filter, CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeAsync(int id, CancellationToken cancellationToken);
    Task<bool> AddEmployeeAsync(Employee entity, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeeAsync(Employee entity, CancellationToken cancellationToken);
    Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken);
}
