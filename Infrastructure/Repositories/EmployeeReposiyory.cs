using Application.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeReposiyory(AppDbContext appDbContext) : IEmployeeRepository
{
    public async Task<(List<Employee> Items, int TotalRecords)> GetEmployeesAsync(
        EmployeeFilter filter,
        CancellationToken cancellationToken)
    {
        var query = appDbContext.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = $"%{filter.Search.Trim()}%";
            query = query.Where(e =>
                EF.Functions.ILike(e.FirstName!, pattern) ||
                EF.Functions.ILike(e.LastName!, pattern) ||
                EF.Functions.ILike(e.Email!, pattern));
        }

        if (filter.DepartmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == filter.DepartmentId.Value);
        }

        if (filter.PositionId.HasValue)
        {
            query = query.Where(e => e.PositionId == filter.PositionId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(e => e.IsActive == filter.IsActive.Value);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(e => e.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalRecords);
    }

    public Task<Employee?> GetEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        return appDbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<bool> AddEmployeeAsync(Employee entity, CancellationToken cancellationToken)
    {
        await appDbContext.Employees.AddAsync(entity, cancellationToken);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateEmployeeAsync(Employee entity, CancellationToken cancellationToken)
    {
        appDbContext.Employees.Update(entity);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        var deletedRows = await appDbContext.Employees
            .Where(entity => entity.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deletedRows > 0;
    }
}
