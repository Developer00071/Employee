using Application.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<(List<Department> Items, int TotalRecords)> GetDepartmentsAsync(DepartmentFilter filter, CancellationToken cancellationToken);
    Task<Department?> GetDepartmentAsync(int id, CancellationToken cancellationToken);
    Task<bool> AddDepartmentAsync(Department entity, CancellationToken cancellationToken);
    Task<bool> UpdateDepartmentAsync(Department entity, CancellationToken cancellationToken);
    Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken);
}
