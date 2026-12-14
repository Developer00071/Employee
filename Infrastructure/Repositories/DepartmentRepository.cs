using Application.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DepartmentRepository(AppDbContext appDbContext) : IDepartmentRepository
{
    public async Task<(List<Department> Items, int TotalRecords)> GetDepartmentsAsync(
        DepartmentFilter filter,
        CancellationToken cancellationToken)
    {
        var query = appDbContext.Departments.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query = query.Where(d => EF.Functions.ILike(d.Name, $"%{filter.Name.Trim()}%"));
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(d => d.Name)
            .ThenBy(d => d.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalRecords);
    }

    public Task<Department?> GetDepartmentAsync(int id, CancellationToken cancellationToken)
    {
        return appDbContext.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<bool> AddDepartmentAsync(Department entity, CancellationToken cancellationToken)
    {
        await appDbContext.Departments.AddAsync(entity, cancellationToken);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateDepartmentAsync(Department entity, CancellationToken cancellationToken)
    {
        appDbContext.Departments.Update(entity);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken)
    {
        var deletedRows = await appDbContext.Departments
            .Where(entity => entity.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deletedRows > 0;
    }
}
